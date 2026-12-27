A movie rental company has `n` shops, numbered from 0. Each entry `[shop, movie, price]` says that the shop has one copy of the movie and rents it out at that price. At the start, every copy is free.

Build a class `MovieRentingSystem` with these operations.

- `MovieRentingSystem(n, entries)` creates the system from the number of shops and the list of copies. The copies come in any order.
- `search(movie)` returns the shops with a free copy of the movie, cheapest first. On equal prices, the smaller shop number comes first. Return at most 5 shops, or an empty list if there are none. The movie may be one that no shop has.
- `rent(shop, movie)` rents out that shop's copy of the movie. The copy is always free when this is called.
- `drop(shop, movie)` brings that copy back to the shop, so it is free again. The copy is always rented when this is called.
- `report()` returns the rented copies as `[shop, movie]` pairs, cheapest first. On equal prices, the smaller shop comes first, and then the smaller movie. Return at most 5 pairs, or an empty list if nothing is rented.

The picture shows the first example: the copies, and the calls made on them.

<figure data-figure="question"></figure>

## Constraints
- `1 <= n <= 3 * 10^5`
- `1 <= entries.length <= 10^5`
- `0 <= shop < n`
- `1 <= movie <= 10^4` and `1 <= price <= 10^4`
- Each shop has at most one copy of a movie.
- At most 10^5 calls in total are made to `search`, `rent`, `drop` and `report`.
