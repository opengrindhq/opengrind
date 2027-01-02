## Pick each number by counting the ways to finish

We know which position we want, but not what stands there.

The simplest way is to build every alternating permutation in order, smallest number first at each place, and stop at position `k`. That is correct, but the list explodes. For `n = 20` it already holds about 26 trillion permutations, and `k` can be 10^15. We would build the first `k` only to keep one.

We don't need the ones before the answer. We only need to know how many there are, so we can pass them in groups.

In lexicographic order, all permutations that start with the same numbers stand together. So fix a first number and ask: how many ways are there to finish?

<figure data-figure="count-completions"></figure>

Odd and even take turns, so each empty place needs one or the other. The odd numbers left go in the odd places in any order, and the even numbers left go in the even places. With `a` odd and `b` even numbers left, that is `a! × b!` ways (`0!` is 1). If the numbers left can't take turns, it is 0.

Only how many are left matters, never which ones. So each count is one multiplication.

Now walk through the places. At each one, try the unused numbers from small to large, and skip any that can't follow the number before it. Compare `k` with the count:

- If `k` is larger, the answer is past this whole group. Take the count away from `k` and try the next number.
- Otherwise the answer is inside this group. Keep the number and move to the next place.

The picture below runs this with `n = 5` and `k = 7`. Watch the first step rule out a whole row.

<figure data-figure="walk"></figure>

### When there is no answer

First count all of them, and return an empty list if `k` is larger. For an odd `n` there is one more odd number than even, so every one starts odd. For an even `n`, half start odd and half start even. Forgetting the second half is the trap.

<figure data-figure="even-start"></figure>

### Why it is correct

Each group we pass lies wholly before the answer, because `k` is larger than its count. We stop at the first group that holds position `k`, so we never pass the answer. Each time, `k` becomes the position inside what is left. When every place is filled, one permutation remains, and it is the answer.

### Large counts

With `n = 100`, a count such as `50! × 50!` fits in no 64-bit integer. We only ask whether `k` fits inside it, and `k` is at most 10^15. So cap every count at 2 × 10^15: a capped count is still larger than any `k`. Python's integers grow as needed, so its version needs no cap.

### Cost

There are `n` places, and each tries at most `n` numbers with one multiplication each. Taking a number out of the list also costs up to `n`. That is O(n²) time. The factorials, the unused numbers and the answer take O(n) space.
