## Try every start and extend to the right

Take a starting position. Walk right one value at a time, counting the odd values in the piece so far. Each time the count is exactly k, that piece is nice. Once the count goes above k, stop, because any longer piece from this start also has too many.

This is correct, and the early stop helps. But when the odd values are rare or evenly spread, a piece can run through most of the array before it stops. For 50,000 values that is O(n²) time in the worst case, O(1) space.

## Running odd count with a table of earlier counts

Walk the list once and keep a running count of odd values. Call it the total so far. A piece that starts just after some earlier position and ends at the current position holds exactly k odd values when the total now is k more than the total at that earlier position.

So keep a table: for each total, how many earlier positions had it. Start with one position at total zero, for the empty start. At each value, update the total, add the table entry for total minus k to the answer, then record the new total in the table.

Take `nums = [4, 5, 4, 4, 7, 9]` with k = 1. The table starts as {0: 1}. The values 4 and 5 give totals 0 and then 1. At 5 the total is 1, and the table entry for 0 is 2 (the empty start and the position after the first 4), so the answer is 2. The next 4 and 4 keep the total at 1, each adding 2 more. The 7 makes the total 2 and adds the entry for 1, which is 3. The 9 makes the total 3 and adds the entry for 2, which is 1. The answer is 2 + 2 + 2 + 3 + 1 = 10.

Each value does one lookup and one update, so time is O(n). The table holds at most n + 1 totals, so space is O(n).
