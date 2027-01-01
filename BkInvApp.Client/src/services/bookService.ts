import type {Book, CreateBook} from "../types/Book";

const API_BASE_URL = import.meta.env.VITE_API_URL;
const BOOKS_ENDPOINT = `${API_BASE_URL}/api/books`;

export async function getAllBooks(): Promise<Book[]>{
    const response = await fetch(BOOKS_ENDPOINT);
    if (!response.ok){
        throw new Error(`Failed to retrieve books. Status: ${response.status}`);
    }
    return await response.json();
}

export async function searchBooks(filters: {
    title?: string; 
    author?: string; 
    genre?: string; 
    publicationDate?: string; 
    isbn?: string;
}
): Promise<Book[]>{
    const queryParams = new URLSearchParams();
    if (filters.title) queryParams.append("Title", filters.title);

    if (filters.author) queryParams.append("Author", filters.author);

    if (filters.genre) queryParams.append("Genre", filters.genre);

    if (filters.publicationDate) queryParams.append("PublicationDate", filters.publicationDate);

    if (filters.isbn) queryParams.append("ISBN", filters.isbn);

    const response = await fetch( `${BOOKS_ENDPOINT}/search?${queryParams.toString()}` );

    if (!response.ok){
        throw new Error(`Failed to search books. Status: ${response.status}`);
    }
    return await response.json();
}

export async function addBook(book: CreateBook): Promise<Book>{
    const response = await fetch(BOOKS_ENDPOINT, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(book) });
    if (!response.ok) { 
        throw new Error( `Failed to add book. Status: ${response.status}` );
        }
    return await response.json();
}

export async function deleteBook(id: number): Promise<void>{
    const response = await fetch( `${BOOKS_ENDPOINT}/${id}`, { method: "DELETE" } );
    if (!response.ok){
        throw new Error(`Failed to delete book. Status: ${response.status}`);
    }
}