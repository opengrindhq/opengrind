## Try one row, then two, then three

Two equal numbers can't share a subsequence, because it has to go up at every step. So copies need more subsequences. But every extra subsequence needs `k` numbers of its own. We don't know how many to make.

The simplest way is to try. Think of each subsequence as a row. Start with one row and deal the numbers into it. If a number meets its equal there, start again with two rows and deal in turn, like cards. Then three rows, and so on.

The picture below does this on the first example, where `k` is 3. Watch what happens to the two 4s.

<figure data-figure="deal-rows"></figure>

Dealing in turn is as good as any split, for two reasons:

- **It keeps copies apart.** Equal numbers are neighbours in the list. With `r` rows, any `r` neighbours land in `r` different rows. So a row gets two copies only when a value has more than `r` copies, and then no split into `r` subsequences works.
- **It keeps the rows even.** Their lengths differ by at most one. So if the list has at least `r × k` numbers, every row gets at least `k`.

We stop when `r × k` is more than `n`, the length of the list, because that many rows can't all be filled.

There are up to `n / k` row counts to try, and each deal reads up to `n` numbers. That is O(n² / k) time, and O(n) space for the rows. One large test ends in 60,000 copies of the same number, with `k = 4`. This approach tries 50,000 row counts there, and every one fails.

## Count the most repeated value

The deals told us when a row count fails: when some value has more copies than there are rows. So we don't need to deal at all. **The value with the most copies sets the fewest subsequences that can work.** Call its count `most`.

Each subsequence has at least `k` places to fill, so together they need `most × k` numbers. The picture below counts the first example. Each time the highest count grows, `k` more places appear under the list. Compare the two strips at the end.

<figure data-figure="count-fits"></figure>

Two 4s force two subsequences, so 6 places. There are 7 numbers, which is enough.

The third example is `[5, 5, 5, 6]` with `k = 2`. Here the places outgrow the list.

<figure data-figure="count-short"></figure>

### Why one comparison is enough

If `most × k` is more than `n`, the answer is NO. There must be at least `most` subsequences, and there aren't enough numbers to fill them.

If `most × k` is at most `n`, the answer is YES. Deal the numbers in turn to `most` rows. No row gets two copies, and every row gets at least `k` numbers. Any numbers left over just make some rows longer, which is allowed.

An exact fit counts too. `[10, 10, 20, 20, 30, 30, 40, 40]` with `k = 4` needs 8 places and has 8 numbers. Writing `<` in place of `<=` gets it wrong.

In C++ and Java, work out `most × k` in 64 bits. Both can be large, and the product can pass the 32-bit limit.

### Cost

We read each number once and do constant work, so this is O(n) time. The map keeps one count for each different value, so it takes O(n) space.

Because equal numbers are neighbours, we could keep only the length of the current run of equal numbers. That brings the space down to O(1). The map version has one advantage: it counts correctly in any order.
