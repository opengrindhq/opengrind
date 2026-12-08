## Test each number

Walk up from 2. For each number, try dividing it by every candidate from 2 up to its square root. If nothing divides it, it is prime, so count it. Stop at the nth one. This is correct. A prime near 104,729 needs about 320 divisions to confirm, so the total work grows like `O(M sqrt M)`, where M is the answer. The extra space is `O(1)`.

## Cross out multiples

Instead of checking numbers one at a time, mark them off. Start with 2. It is unmarked, so it is prime, and you cross out its multiples 4, 6, 8, and so on. The next unmarked number, 3, is prime, so cross out its multiples from 9 on. Each composite is crossed out by its smallest prime factor, and no number is handled more than a few times.

Work through `n = 6`. Walk up the list:

- 2 is unmarked, so it is the 1st prime. Mark 4, 6, 8, 10, 12.
- 3 is unmarked, so it is the 2nd prime. Start at its square, 9, and mark 9 and 12. (12 was already marked by 2.)
- 4 and 6 are marked. 5 is unmarked, so it is the 3rd prime. Its square, 25, is past 13, so nothing new is marked.
- 7 is the 4th prime. Its square, 49, is past 13, so nothing new is marked.
- 11 is the 5th prime.
- 13 is the 6th prime. Return 13.

The fixed range of 110,000 is enough, because the 10,000th prime is 104,729. The whole run takes `O(M log log M)` time and `O(M)` space, where M is the range. If you answer many queries, build the list once and reuse it, so each query is a lookup. With n up to 10,000 even trial division finishes within the limit, so the sieve matters mostly when the list is reused.
