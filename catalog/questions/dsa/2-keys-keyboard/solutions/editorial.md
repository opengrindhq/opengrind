## Try every divisor

A copy costs a step and adds nothing. It pays off only through the pastes after it, and it isn't clear when to copy again.

So look at one copy and the pastes that follow it. Copy `d` letters and paste them `p` times, and the screen shows `d × (p + 1)` letters. The screen was multiplied by a whole number, and the steps are that same number: one copy and `p` pastes. Call this a jump. A jump of times 3 costs 3 steps.

Say we want `i` letters. The screen copied last must hold a divisor of `i`, a length that fits into it evenly. If we know the fewest steps for every shorter length, we can try each divisor and keep the cheapest.

The picture below does this for 6 letters. Each step tries one copied screen. Copying 4 or 5 letters never lands on a length up to 6, so they have no row. Watch the last column: going through 2 or 3 letters beats pasting single letters.

<figure data-figure="every-copy"></figure>

It is correct, because the last jump starts from some divisor, and every divisor is tried. Filling a table of smaller answers like this is called dynamic programming.

Each length checks every shorter one, so this is O(n²) time. The table takes O(n) space. For 1000 letters that is about half a million checks, which is fast enough. But a single length needs only a few of those boxes.

## Undo the shortest jump first

A long jump can be cut into shorter ones, and cutting never costs more. The picture shows why, for 12 letters. One long jump pays for every box. Two short jumps pay only for the rows, then for the letters in a row.

<figure data-figure="cut"></figure>

So cut every jump until it can't be cut again. The jumps still multiply to `n`, and none of them splits further. Those are the prime factors of `n`, and the answer is their sum.

To find them, work backwards from `n`. Try each `d` from 2 up. While `d` divides what is left, let the last jump be times `d`. Pay `d` steps and divide by `d`. The first `d` that fits is always prime, because its own factors were tried before it.

In the picture below, watch the blue part. It is the screen we still have to explain, and each jump makes it shorter.

<figure data-figure="last-jump"></figure>

This needs no table, so space is O(1). But when `n` is prime, nothing fits until `d` reaches `n` itself. That is O(n) time.

## Add up the prime factors

Most of that search is wasted, because we can stop early. Look at the last step of the picture. With 3 left, trying `d = 3` was not needed.

If the leftover split in two, its smaller part would be at most its square root. We have already divided out everything smaller than `d`. So once `d × d` is larger than the leftover, the leftover is prime. It is one last jump, and we add it as it is.

Finding factors this way is called trial division.

### The traps

Don't lose the leftover. For `n = 7` the loop never divides anything, and all 7 steps come from it. When `n` is 1 nothing is left, so the answer is 0.

Add the factors, don't count them. For `n = 8` there are three factors, all 2, but the answer is 6.

Try every `d`, not only 2 and 3. For `n = 25` neither divides it, so that shortcut pays 25 steps. Two jumps of times 5 cost only 10.

### Cost

The loop runs at most to the square root of `n`, and each division at least halves what is left. That is O(√n) time. Only the total, `n` and `d` are kept, so space is O(1).
