## Write the whole word

We want one letter, but the word around it doubles at every operation. The simplest way is to follow the rules. Write the word, add its copy, repeat, then read letter `k`.

The picture below does this for the third example, where `k` is 7 and the operations are 1, 0, 1. The newly added half of each word is blue.

<figure data-figure="write-out"></figure>

This is correct, but the length grows too fast. After 20 operations the word has about a million letters. The limits allow 100 operations, and `k` up to 100 trillion. Writing that many letters would fill any computer's memory. With `m` operations, this takes O(2^m) time and O(2^m) space.

## Trace the position back through the operations

Look at the last row above. Its older half is the word above it, unchanged. Its newer half, in blue, is a copy of that same word.

**So every letter comes from exactly one letter of the word before it.** We can follow our one letter back to the first `a`, and never write the others. All we need to remember is how many times it was shifted.

Counting positions from 0 makes the sums easy, so `index = k - 1`. Before operation `i` the word has `2^i` letters. That is `half`, where the newer half starts. At each operation, from the last to the first, there are two cases:

- **`index` is below `half`.** Our letter is in the older half. It stays at the same index, with no shift.
- **`index` is `half` or more.** Our letter is in the copy. It came from `index - half`, and it was shifted once if the operation is 1.

The picture below follows the letter from the third example. From the blue half we jump left, along the arrow. From the older half we go straight up.

<figure data-figure="trace-back"></figure>

The code starts from the letter `a` and moves it forward by `shifts`. The alphabet has 26 letters, so 26 shifts bring us back to `a`. That is why the code uses `shifts % 26`.

### Why it's correct

At every step, the answer is the letter where we stand, moved forward by `shifts`. At the start we stand on the answer itself, with no shifts. Each step moves to the letter ours was made from, and counts the shift if there was one. So the statement stays true all the way up to the first word, whose only letter is `a`.

### Three ways to get it wrong

- **Counting every 1.** An operation only shifts the copy. In the third example the first operation is 1, but our letter was in the older half. Counting it gives `c`, and the answer is `b`.
- **Leaving out the minus one.** With `index = k`, the code answers for the letter after ours. For `k = 1` and one operation, 1, it returns `b`, and the answer is `a`.
- **Not wrapping.** In the test `shifts-past-z` the letter is shifted 27 times. Without `% 26` the result is not a letter at all. With it, we get `b`.

### Cost

Each operation takes one comparison and at most one subtraction. That is O(m) time for `m` operations, at most 100 steps however large `k` is. We keep only `index` and `shifts`, so the space is O(1).

In C++ and Java, `2^i` doesn't fit in a 64-bit integer once `i` passes 62. Those operations can be skipped. Their older half is longer than any `k`, so our letter is always in it.
