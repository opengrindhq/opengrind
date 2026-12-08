A movie rental company has n shops. Each entry `[shop, movie, price]` says that the shop holds one copy of the movie, rented out at that price. A shop holds at most one copy of any movie. At the start, every copy is free.

Build a class `MovieRentingSystem` with these operations.

- `MovieRentingSystem(n, entries)` creates the system from the shop count and the list of copies.
- `search(movie)` returns up to 5 shops that have a free copy of the movie, cheapest first. Ties go to the smaller shop number. If no shop has a free copy, return an empty list.
- `rent(shop, movie)` takes that shop's copy of the movie out of circulation. The copy is guaranteed to be free.
- `drop(shop, movie)` returns a rented copy to that shop. The copy is guaranteed to be rented.
- `report()` returns up to 5 rented copies as `[shop, movie]` pairs, cheapest rental first. Ties go to the smaller shop, and then to the smaller movie. If nothing is rented, return an empty list.

## Constraints
- `1 <= n <= 3 * 10^5`
- `1 <= entries.length <= 10^5`
- `0 <= shop < n`
- `1 <= movie <= 10^4` and `1 <= price <= 10^4`
- Each shop holds at most one copy of a movie.
- At most 10^5 calls in total are made to `search`, `rent`, `drop` and `report`.
