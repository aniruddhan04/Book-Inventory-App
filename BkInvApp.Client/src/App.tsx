"use client";
import React, {useState, useEffect} from "react";
import {Bookshelf, type BookshelfBook} from "@/components/motion/bookshelf";
import type {Book, CreateBook} from "./types/Book";
import {getAllBooks, searchBooks, addBook, deleteBook} from "./services/bookService";
import './styles/BookSearch.css';

function App() {
    const [books, setBooks] = useState<Book[]>([]);
    const [searchFilters, setSearchFilters] = useState({
        title: "",
        author: "",
        genre: "",
        publicationDate: "",
        isbn: ""
    });
    const [newBook, setNewBook] = useState<CreateBook>({
        title: "",
        author: "",
        genre: "",
        publicationDate: "",
        isbn: ""
    });
    const [addingBook, setAddingBook] = useState(false);
    const [successMessage, setSuccessMessage] = useState("");
    const [selectedBookId, setSelectedBookId] = useState<string|null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [sound] = useState(true);

    const mapBookToBookshelf=(book:Book, index:number):BookshelfBook=>{
    const colors = [
        "#5b6248",
        "#2f3a4a",
        "#b5452f",
        "#e3d7b8",
        "#1f4e79",
        "#3b3b3b",
        "#d9a93f",
        "#3f6b4f"
    ];

    return {
        id: book.id.toString(),
        title: book.title,
        author: book.author,
        color: colors[index % colors.length],
        thickness: 35+(index%4)*5
    };};

    useEffect(()=>{
        const loadBooks = async()=>{
            try{
                setLoading(true);
                setError(null);

                const data = await getAllBooks();
                setBooks(data);
            } catch (err){ setError(err instanceof Error?err.message:"Failed to load books.");
            } finally{ setLoading(false);}
        };
        loadBooks();
    },[]);

    const BOOKS:BookshelfBook[]=books.map((book, index)=>mapBookToBookshelf(book, index));

    const handleSearch = async(event:React.SubmitEvent<HTMLFormElement>)=>{
        event.preventDefault();
        try{
            setLoading(true);
            setError(null);

            const filters = Object.fromEntries(Object.entries(searchFilters).filter(([,value])=>value.trim()!==""));
            const results = await searchBooks(filters);
            setBooks(results);
        } catch (err){ setError(err instanceof Error?err.message:"Search failed.");
        } finally { setLoading(false);}
    };

    const handleReset = async()=>{
        try{
            setLoading(true);
            setError(null);

            const data = await getAllBooks();
            setBooks(data);
            } catch (err){ setError(err instanceof Error?err.message:"Failed to load books.");
            } finally{ setLoading(false);}
    };

    const handleAddBook = async(event:React.SubmitEvent<HTMLFormElement>)=>{
        event.preventDefault();
        try{
            setAddingBook(true);
            setError(null);
            setSuccessMessage("");

            await addBook(newBook);
            setNewBook({title:"",author:"",genre:"",publicationDate:"",isbn:""});
            const data = await getAllBooks();
            setBooks(data);
            setSearchFilters({title:"",author:"",genre:"",publicationDate:"",isbn:""});
            setSuccessMessage("Book successfully added!");
        } catch (err){ setError(err instanceof Error?err.message:"Failed to add book.");
        } finally { setAddingBook(false);}
    };

    const handleDeleteBook = async()=>{
        if (!selectedBookId) return;
        const selectedBook = books.find(book=>book.id.toString()===selectedBookId);
        if (!selectedBook) return;

        const confirmed = window.confirm(`Want to delete ${selectedBook.title}?`);
        if (!confirmed) return;

        try{
            setLoading(true);
            setError(null);
            setSuccessMessage("");

            await deleteBook(selectedBook.id);

            setBooks(previousBooks=>previousBooks.filter(book=>book.id!==selectedBook.id));

            setSelectedBookId(null);
            setSuccessMessage(`${selectedBook.title} was successfully deleted.`);
        } catch (err){ setError(err instanceof Error?err.message:"Failed to delete book.");
        } finally { setLoading(false);}
    };
    
  return (
    <main className="min-h-screen w-full flex flex-col items-center justify-center gap-3 p-6">
    {
    loading?(<p>Loading books from database...</p>): 
    error?(<p className="text-red-400">Error: {error}</p>):       
    books.length===0?(<p>No books found in the database.</p>):
    (<Bookshelf books={BOOKS} value={selectedBookId} onValueChange={setSelectedBookId} sound={sound} className="w-full"/>)
    }

    {selectedBookId&&(<div className="search-actions">
        <button onClick={handleDeleteBook} className="search-btn" disabled={loading}> {loading?"Deleting...":"Delete Selected Book"}</button>
    </div>)}
    
    {!loading&&!error&&books.length>0&&(
    <form onSubmit={handleSearch} className="search-form">
        <div className="search-grid">
            <div className="form-group">
                <label>Title</label>
                <input type="text" value={searchFilters.title} onChange={(e) => setSearchFilters({ ...searchFilters, title: e.target.value})} placeholder="Search by title..."/> 
            </div>
            <div className="form-group"> 
                <label>Author</label>
                <input type="text" value={searchFilters.author} onChange={(e) => setSearchFilters({ ...searchFilters, author: e.target.value})} placeholder="Search by author..."/> 
            </div>
            <div className="form-group"> 
                <label>Genre</label>
                <input type="text" value={searchFilters.genre} onChange={(e) => setSearchFilters({ ...searchFilters, genre: e.target.value})} placeholder="Search by genre..."/> 
            </div>
            <div className="form-group">
                <label>Publication Date</label>
                <input type="date" value={searchFilters.publicationDate} onChange={(e) => setSearchFilters({ ...searchFilters, publicationDate: e.target.value})}/> 
            </div>
            <div className="form-group"> 
                <label>ISBN</label>
                <input type="text" value={searchFilters.isbn} onChange={(e) => setSearchFilters({ ...searchFilters, isbn: e.target.value }) } placeholder="Search by ISBN..."/> 
            </div>
        </div>
        <div className="search-actions">
            <button type="button" className="reset-btn" onClick={handleReset} disabled={loading}>Reset</button>
            <button type="submit" className="search-btn" disabled={loading}>Search</button>
        </div>
    </form>)}

    {!loading&&!error&&books.length>0&&(
    <form onSubmit={handleAddBook} className="search-form">
        <h2>Add New Book</h2>
        <div className="search-grid">
            <div className="form-group">
                <label>Title</label>
                <input required type="text" value={newBook.title} onChange={(e) => setNewBook({ ...newBook, title: e.target.value})} placeholder="Book title"/> 
            </div>
            <div className="form-group"> 
                <label>Author</label>
                <input required type="text" value={newBook.author} onChange={(e) => setNewBook({ ...newBook, author: e.target.value})} placeholder="Author name"/> 
            </div>
            <div className="form-group"> 
                <label>Genre</label>
                <input required type="text" value={newBook.genre} onChange={(e) => setNewBook({ ...newBook, genre: e.target.value})} placeholder="Genre"/> 
            </div>
            <div className="form-group">
                <label>Publication Date</label>
                <input required type="date" value={newBook.publicationDate} onChange={(e) => setNewBook({ ...newBook, publicationDate: e.target.value})}/> 
            </div>
            <div className="form-group"> 
                <label>ISBN</label>
                <input required type="text" value={newBook.isbn} onChange={(e) => setNewBook({ ...newBook, isbn: e.target.value }) } placeholder="ISBN"/> 
            </div>
        </div>
        <div className="search-actions">        
            <button type="submit" className="search-btn" disabled={addingBook}>{addingBook?"Adding Book...":"Add Book"}</button>
        </div>
        {successMessage&&(<p className="text-green-500 text-sm">{successMessage}</p>)}
    </form>)}

    </main>
        );
}

export default App;