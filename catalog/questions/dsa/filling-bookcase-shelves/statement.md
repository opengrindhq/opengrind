You have a row of books. `books[i] = [thickness, height]` describes book `i`. Every shelf in a bookcase is `shelf_width` wide.

Put all the books on shelves, from the top shelf down, in the order they are given. Each shelf holds the next one or more books in the list. Their thicknesses may add up to at most `shelf_width`.

A shelf is as high as the tallest book on it. The bookcase is as high as all its shelves added together.

Return the lowest height the bookcase can have.

<figure data-figure="question"></figure>

## Constraints

- `1 <= books.length <= 1000`
- `1 <= thickness <= shelf_width <= 1000`
- `1 <= height <= 1000`
