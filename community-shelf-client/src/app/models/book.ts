export interface Book {
  id: number;
  title: string;
  author: string;
  isAvailable: boolean;
  owner: string;
  phonenumber: string;
  email: string;
  imageUrl?: string;
}