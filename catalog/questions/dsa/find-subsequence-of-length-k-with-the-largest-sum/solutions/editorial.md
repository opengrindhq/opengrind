## Try every choice of k numbers

The question asks for two things at once: the largest total, and numbers that keep their order. Handling both together is what makes it look hard.

The simplest way is to try every choice of `k` positions. Add up the numbers at those positions, and keep the choice with the largest total. Always write the positions from left to right, and the order takes care of itself.

The picture below does this on the first example, where `k = 2`. Five numbers give ten pairs.

<figure data-figure="every-choice"></figure>

It is correct, because every allowed answer is one of these choices. But the number of choices, written C(n, k), grows very fast. For 1000 numbers and `k = 500` it has 300 digits, so the program would never finish.

Adding up one choice takes O(k), so the time is O(C(n, k) × k). The space is O(k), for the best choice so far.

## Rank the numbers once

The insight is that the two things can be handled one after the other. Adding gives the same total in any order. So first find which numbers to keep, and only then put them in order.

Which numbers? The `k` largest. One ranking finds them, and no total has to be compared.

The picture below runs this on a list where the ranking and the list disagree. Watch the positions: they travel with the numbers, and they bring the order back.

<figure data-figure="rank-once"></figure>

In code, we rank the positions, not the numbers alone:

1. Sort the positions so that the largest number comes first.
2. Keep the first `k` positions.
3. Sort those `k` positions from smallest to largest, and read the numbers there.

### Why it is correct

Take any other choice of `k` numbers. It holds some numbers we left out, in place of the same count of numbers we kept. No number left out is larger than a kept one. So the other total can't be larger than ours.

This works for negative numbers too. We must choose exactly `k`, so in `[-4, -9, -2, -7]` with `k = 2` the best is -4 and -2.

### Two traps

The first is returning the numbers by size. On `nums = [3, 1, 2]` with `k = 2`, going from smallest to largest gives 2, 3. The total is right, but 3 comes before 2 in the list, so the answer is 3, 2.

The second is keeping one copy of each number. The picture below runs that idea on the test `repeats-count`.

<figure data-figure="one-copy"></figure>

Ranking positions avoids this, because equal numbers still have different positions. When equal numbers compete for the last place, either may be kept. The total is the same.

### Cost

Sorting all the positions takes O(n log n) time. Sorting the `k` kept ones takes O(k log k), which is never more. The ranking holds every position, so the space is O(n).

If `k` is small, a min-heap can do better. It holds the `k` largest numbers so far, with the smallest of them on top, ready to be replaced. That takes O(n log k) time to choose them. The kept positions still have to be put in list order at the end.
