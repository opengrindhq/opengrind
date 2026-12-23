## Recurse from the definition

The rule for each value is given, but it doesn't give the value directly. To know the value at position `n`, we first need the two values before it.

The simplest way is to ask for them. A function that finds the value at `n` can call itself for `n - 1` and `n - 2`, then add what comes back. It stops at positions 0 and 1, whose values are given.

The picture below finds the value at position 4. The purple box is the sum being made, and the blue boxes are the two values it adds. Watch position 2: it turns orange when it is worked out a second time.

<figure data-figure="calls"></figure>

This is correct, because every sum follows the rule itself. But no answer is kept, so the same position is worked out each time it is needed. That happens more and more as `n` grows. Position 4 takes 9 calls, and position 30 takes 2,692,537.

Each call makes at most two more, and the tree is `n` levels deep. That is O(2^n) time. The calls waiting on each other take O(n) space.

## Keep the last two values

Start from the other end. The first two values are known, and adding them gives the third. Each value is then worked out once, on the way up to `n`.

Each sum needs only the two values just before it. So keep two numbers, `older` and `newer`, standing on neighbouring positions. Their sum is the next value. Then both move up one position, and the value `older` stood on is never needed again.

The picture below does this for the same `n = 4`. Each step adds the two blue boxes, then moves both names up. Watch the crossed-out boxes: they are the values we no longer hold.

<figure data-figure="keep-two"></figure>

Building each answer from smaller answers already known is called dynamic programming. Here only the last two answers are ever stored.

### Why it's correct

`older` starts on position 0 and `newer` on position 1. Each pass moves both up by exactly one, and the sum it makes is the rule of the sequence. So after `n` passes, `older` stands on position `n`.

That is why we return `older`. Returning `newer` goes one position too far: on `n = 6` it gives 13, but the answer is 8. It also gives 1 on `n = 0`, where no pass runs and the answer is 0.

The order inside the loop matters too. Make the sum first, then move `older`, then `newer`. If `older` moves first, the sum adds `newer` to itself, and `n = 5` returns 16, not 5.

### Cost

The loop runs `n` times and makes one addition each time, so it takes O(n) time. It keeps the same few numbers however large `n` is, so it uses O(1) space. The largest answer, at position 30, is 832,040, which fits in a 32-bit integer.
