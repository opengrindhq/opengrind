## Pattern

Sort with the index attached. The answer is a position in the input, so each value carries its index through the sort, and the index also breaks ties.

## Key insight

Within one query every piece has the same length, zeros in front included. Strings of equal length compare exactly like the numbers they stand for. So sort pairs of piece and index, and read place k.

## Questions that lead there

1. Show `question`. Take the second query. What is left of each string, and which piece is smallest?
2. Two of the pieces are equal. Which one takes the earlier place, and what in the statement says so?
3. A piece can have 100 digits. What could go wrong if you turned it into an integer?
4. So compare them as text. When does text order put 100 before 42? Show `keep-zeros` up to the dropped zero.
5. Why can't that happen between two pieces of one query? Now show the zero kept.
6. After sorting the pieces, how do you know which string each one came from?
7. If you sort pairs of piece and index, what happens when two pieces are equal?
8. Show `each-query`, then step through it. Before each step, ask which index will be at place k.
9. In a sorted list, at which position does place k sit?
10. What would change if ties went to the higher index? Show `later-first`, then step through it.

## Traps

- **Breaking ties the wrong way.** Ask which of two equal pieces comes first. Let them run `ties-by-index`.
- **Keeping the wrong end.** Ask which digits of 305 are left when trim is 2. Let them run `unsorted-digits`.
- **Cutting the list itself.** The next query may need more digits. Ask what is left to cut from. Let them run `example-1`.
- **Turning long pieces into fixed-size numbers.** Ask how many digits a 64-bit integer holds. Let them run `large-nines`.
- **Using k as the position.** Ask what position the smallest piece sits at. Let them run `rising-values`.

## Prerequisites

- Sorting a list of pairs, and how two pairs are compared.
- Taking the last few characters of a string.
- Place value: what a digit in the tens or the hundreds is worth.
