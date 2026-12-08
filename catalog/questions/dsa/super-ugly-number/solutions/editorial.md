## Merge the multiples of each prime

Every super ugly number after 1 is an earlier super ugly number times one of the primes. So instead of testing integers one by one, build the sequence in order.

Keep one pointer per prime. Each pointer marks the earliest number in the sequence that this prime has not multiplied yet. A prime's next candidate is that number times the prime. Put one candidate per prime into a heap.

To add the next value, take the smallest candidate from the heap. Append it to the sequence. Every prime whose candidate equals that value must move on, because the value is already in the sequence and must not be listed twice. Each of those primes moves its pointer forward and pushes its new candidate.

Stop when the sequence has `n` numbers and return the last one.

Each value costs a heap operation per prime that produced it, so the total is O(n log k) time, where k is the number of primes, and O(n + k) space.

On the first example, `n = 5` and `primes = [2, 3]`:

| Step | Value taken | Sequence after | Candidates left after the step |
|---|---|---|---|
| 1 | 2 (from 1 times 2) | 1, 2 | 3, 4 (2 times 2) |
| 2 | 3 (from 1 times 3) | 1, 2, 3 | 4, 6 (2 times 3) |
| 3 | 4 (from 2 times 2) | 1, 2, 3, 4 | 6, 6 (3 times 2) |
| 4 | 6, from both primes | 1, 2, 3, 4, 6 | 8 (4 times 2), 9 (3 times 3) |

The fifth number is 6, so the answer is 6.
