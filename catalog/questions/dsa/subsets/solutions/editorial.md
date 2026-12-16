## Double the list one number at a time

Every subset is a choice: keep each number or drop it. So build the answer one number at a time. Start with the empty subset, which is already one answer. For each number, copy every subset found so far and add the number to each copy. Keep the copies beside the originals.

The picture below runs the first example, one number per step. Watch the row of subsets: each number adds a copy of every subset, and the new copies light up.

<figure data-figure="doubling"></figure>

Each number doubles the count. One number gives two subsets, two numbers give four, and so on. The copies are made first, so the subsets already kept never change.

The time is O(n × 2^n), and the space is O(n × 2^n). The answer has 2^n subsets, each with up to n numbers, so writing it out takes that much work. No method can do better than the size of the answer.
