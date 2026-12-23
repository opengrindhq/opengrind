## Count the odd numbers in every piece

Several nice pieces can end at the same number. An even number at the front of a piece can stay or go, and the odd count doesn't change. So finding one nice piece is not enough. We have to count them all.

The simplest way is to try every piece. Fix a start, then take in one number at a time and count the odd ones. When the count is exactly `k`, the piece is nice. When it goes above `k`, stop. A longer piece from this start holds the same odd numbers, so it has too many as well.

The picture below runs this on `nums = [8, 5, 7, 6]` with `k = 1`. The grid beside the list has a cell for every piece: the row is its start, the column its end. A count of 1 turns green, and the pieces skipped by stopping early are crossed out.

<figure data-figure="every-piece"></figure>

It is correct, because every skipped piece has more than `k` odd numbers. The early stop doesn't always help, though. When odd numbers are rare or `k` is large, most pieces are still checked. For 50,000 numbers that can be over a billion pieces. That is O(n²) time and O(1) space, which is too slow.

## Count earlier odd counts in a table

Keep one running count of odd numbers from the front of the list. In `[8, 5, 7, 6]` it goes 0, 1, 2, 2.

Look at the piece `7, 6`. The count at its end is 2. The count just before it was 1. The piece holds what was added in between: 2 − 1 = 1 odd number.

So a piece is nice exactly when the count before it was the current count minus `k`. We don't need to walk back over any piece. We only ask how many times that earlier count came up.

Keep a table from each odd count to the number of times it came up. It starts with count 0 seen once, for pieces that start at the front. For each number:

1. Add 1 to the running count if the number is odd.
2. Work out the count needed: the running count minus `k`.
3. Add the table's entry for it to the answer. If it is below 0, there is nothing to add.
4. Record the running count in the table.

The picture below runs this on the same list. Each row of the grid is now labelled with the odd count before its pieces. Watch the 5: the needed count 0 came up twice, so one look finds two pieces.

<figure data-figure="running-odds"></figure>

A running count like this is called a prefix sum: the sum of a list with 1 for each odd number and 0 for each even one.

### Why nothing is missed

Every piece has one end, and one count just before its start. When we reach that end, the earlier count is already in the table. So each piece is judged once, at its end, and the table counts every start that works.

The entry for the empty start matters. Without it, every nice piece that starts at the first number is missed. On `nums = [5, 4]` with `k = 1`, that mistake returns 0, but the answer is 2.

"Exactly" matters too. Counting pieces with at least `k` odd numbers returns 5 on `nums = [1, 2, 3]` with `k = 1`. The answer is 4, because the whole list holds two odd numbers.

### Cost

Each number costs one lookup and one update, so this is O(n) time. The running count goes from 0 to at most `n`, so the table is an array of `n + 1` entries. That is O(n) space.
