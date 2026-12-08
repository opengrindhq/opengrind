## Try every pair

Check the GCD of every pair of positions `i < j` and keep the largest. With 10,000 elements there are about 50 million pairs, and each GCD takes a few steps. That is O(n^2 log V) time and O(1) space, where V is the largest value. It is correct, but too slow.

## Count multiples of each candidate

Suppose the answer is `d`. Then at least two elements are multiples of `d`. So try candidates from the largest value down to 1. For each candidate `d`, count how many elements are multiples of it, using a count for each value. The first `d` where that total reaches 2 is the answer.

Why the first one is right: the two elements counted for `d` have a GCD that is a multiple of `d`, so it is at least `d`. And the true answer `g` always has two multiples, so the search stops at `g` or above. Anything above `g` with two multiples would give a pair with a bigger GCD, which can't exist.

On the first example, `nums = [4, 6, 9, 15]`:

| Candidate | Multiples present | Total |
|---|---|---|
| 15 | 15 | 1 |
| 9 | 9 | 1 |
| 6 | 6 | 1 |
| 5 | 15 | 1 |
| 4 | 4 | 1 |
| 3 | 6, 9 | 2 |

Candidates with no multiples in the array (14 down to 10, 8 and 7) are left out of the table. At `d = 3` the total reaches 2 and the search stops, so the answer is 3.

Each candidate `d` looks at about V / d values, and these add up to V log V. Counting the input takes O(n). So the time is O(n + V log V) and the space is O(V), where V is the largest value, 100,000 at most.
