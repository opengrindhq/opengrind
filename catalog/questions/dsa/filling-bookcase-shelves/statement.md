You are provided a list `books`, where each `books[i] = [thickness, height]` describes the thickness and height of a book, along with an integer `shelf_width`.

Books must be placed onto shelves in their original sequence. A shelf can hold any contiguous group of books as long as the sum of their thicknesses does not exceed `shelf_width`. The height of a shelf is determined by the tallest book placed on it. The overall bookcase height is the sum of the heights of all its shelves.

Compute the minimum possible total height of the bookcase after arranging all books.

## Constraints

- `1 <= books.length <= 1000`
- `1 <= thickness <= shelf_width <= 1000`
- `1 <= height <= 1000`
