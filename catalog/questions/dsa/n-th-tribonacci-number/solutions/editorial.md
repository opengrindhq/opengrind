## Recursion on the three terms before

The rule tells us how to make a term, but only from the three terms before it. To know term `n`, we first need those three.

The simplest way is to ask for them. A function that finds term `n` can call itself for `n - 1`, `n - 2` and `n - 3`, then add what comes back. It stops at terms 0, 1 and 2, whose values are given.

The picture below finds term 5. The purple box is the sum being made, and the blue boxes are the values it adds. Watch term 3: it turns orange when it is worked out a second time.

<figure data-figure="calls"></figure>

This is correct, because every sum follows the rule itself. But no answer is kept, so the same term is worked out each time it is needed. That happens more and more as `n` grows. Term 5 takes 13 calls, and term 37 takes about 4 billion.

Each step up in `n` makes the tree about 1.84 times larger, so this is O(1.84^n) time. The tree is about `n` levels deep, and the calls waiting on each other take O(n) space.

## Keep the last three terms

Start from the other end. Terms 0, 1 and 2 are known, and adding them gives term 3. Each term is then worked out once, on the way up to `n`.

Each sum needs only the three terms just before it. So keep three numbers, `first`, `second` and `third`, standing on neighbouring terms. Their sum is the next term. Then all three move up one term, and the value `first` stood on is never needed again.

The picture below does this for the same `n = 5`. Each step adds three boxes, then moves the names up. Watch the crossed-out boxes: they are the values we no longer hold.

<figure data-figure="keep-three"></figure>

Building each answer from smaller answers already known is called dynamic programming. Here only the last three answers are ever stored.

### Why it's correct

`first` starts on term 0, `second` on term 1 and `third` on term 2. Each pass moves all three up by exactly one, and the sum it makes is the rule of the sequence. So after `n` passes, `first` stands on term `n`.

That is why we return `first`. Returning `third` goes two terms too far: on `n = 3` it gives 7, but the answer is 2. On `n = 0` no pass runs, and `first` is still 0.

The order inside the loop matters too. Make the sum before moving `first`. If `first` moves early, the sum adds `second` twice, and `n = 4` returns 5, not 4.

### Cost

The loop runs `n` times and makes one sum each time, so it takes O(n) time. It keeps the same few numbers however large `n` is, so it uses O(1) space.

The largest answer, term 37, is 2,082,876,103, which just fits in a 32-bit integer. By then `third` stands on term 39, which doesn't fit. The C++ code keeps its values in 64 bits for that reason.
