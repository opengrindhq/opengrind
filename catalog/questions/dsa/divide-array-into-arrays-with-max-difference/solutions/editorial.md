## Sort, then cut into triples

Sort a copy of the values. Then cut the sorted list into consecutive triples: the first three values, the next three, and so on. For each triple, check that its largest value minus its smallest is at most `k`. If one triple fails, return an empty list. Otherwise return the triples.

Why this is enough: take any valid split. The group holding the smallest value can be swapped for the three smallest values without making any group worse. Repeat with the next smallest values. Each swap keeps every group within `k`, so the consecutive triples are valid whenever some split is.

On the example `[3, 1, 2, 9, 7, 8]` with `k = 2`, the sorted list is `1, 2, 3, 7, 8, 9`. The triples are `[1, 2, 3]` and `[7, 8, 9]`. Each spans 2, so both are within `k`.

Time is O(n log n) for the sort, and space is O(n) for the copy.
