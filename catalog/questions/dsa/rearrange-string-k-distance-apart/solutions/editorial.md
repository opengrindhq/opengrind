## Place the letter with the most copies left

Count the copies of each letter. The hard letter is the one with the most copies, since its copies need the most room. So at each position, place the letter with the most copies left among the letters that are allowed here.

A letter is allowed again only after k - 1 other letters have gone in since it was placed. Keep the letters just placed in a queue. When the queue holds k letters, the oldest one is released, and it goes back to the pool if it still has copies.

Take example-1, "aabbcc" with k = 3. All three letters have 2 copies, so `a` goes first. Then `b`, then `c`. The queue now holds `a`, `b`, `c`, which is 3 = k letters, so `a` is released and it has 1 copy left. The pool holds only `a`, so `a` goes next, and so on. The result is "abcabc", with each letter 3 positions after its copy.

If the pool runs dry while letters are still queued, the placement is stuck, and the answer is the empty string. This is the right answer: the greedy only gets stuck when no arrangement can exist.

Each position takes one choice from at most 26 letters: O(n log 26) time, which is O(n), and the extra space is constant. The JavaScript version scans the 26 letters instead of using a heap, which costs the same here.

When k is 0 or 1, every arrangement is valid, so the original string is returned.
