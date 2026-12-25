## Collect the letters and put them back

Reversing a whole string is easy. Here only the letters may move, and every symbol and digit must stay exactly where it is.

So take the letters out. Copy them into a list, in order. Then read the string again from the left and build the answer:

- A character that is not a letter is copied to the same position.
- A letter's position gets the last letter still in the list, which is then taken off.

The picture below does this on `p-lAn7t!`. Watch the list: it gets shorter only when `c` is on a blue letter.

<figure data-figure="refill"></figure>

This is correct, because the first letter position gets the last letter, the second gets the second-to-last, and so on.

The string is read twice, so this is O(n) time. The list can hold as many letters as the string has characters, so it takes O(n) extra space. Can we do without the list?

## Two pointers from both ends

Look at the first letter and the last letter. Each belongs where the other one is, so they can trade directly.

After that trade, both are finished. The letters between them are the same task again, only smaller.

To find each pair, keep one position at each end of the string, `left` and `right`. At every step, do one of three things:

1. If `left` is not on a letter, move `left` forward by one.
2. If `right` is not on a letter, move `right` back by one.
3. If both are on letters, swap them and move both inward.

Stop when `left` and `right` meet or cross. This is called two pointers.

The picture below runs it on the same string. Watch the grey boxes: they are stepped past and never written.

<figure data-figure="swap-ends"></figure>

### Why it is correct

Every letter outside `left` and `right` has already been swapped into its final position. So when both ends are on letters, they are the first and last letters still waiting, which are partners. If the ends meet on a letter, it is the middle one, and it stays.

Three details matter:

- **Capitals are letters too.** Miss them, and the others are paired wrongly. The picture below shows that version going wrong on `Mo-Ti_`.
- **Only the end that is on a symbol moves.** In `?abc`, `left` is on the `?` and `right` is on the `c`. Moving both walks past the `c` without swapping it, and the result is `?bac`. The answer is `?cba`.
- **Letters are two ranges, not one.** Between `Z` and `a` in ASCII sit a few symbols, such as `_` and `^`. A test for anything from `A` to `z` would move the `_` in `Mo-Ti_`.

<figure data-figure="missed-capital"></figure>

### Cost

Each step moves `left` or `right` by one, or both, and they never turn back. So there are at most `n` steps, each with constant work. That is O(n) time.

The swaps happen inside one array of characters, with only a few values stored beside it. So this is O(1) extra space beyond that array. In a language where a string can't be changed, making the array is itself an O(n) copy.
