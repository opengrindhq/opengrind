## Try every divisor

A copy costs a step and adds nothing. It pays off only through the pastes after it. When is it time to copy again?

So look at one copy and the pastes that follow it. Copy 3 letters and paste them twice, and the screen shows 9. It was multiplied by 3, and it took 3 steps: one copy and two pastes. Call this a jump. A jump costs the number it multiplies by.

Say we want `i` letters. Every paste adds the whole copied screen. So the screen copied last must fit evenly into `i`: its length is a divisor of `i`. If we know the fewest steps for every shorter length, we can try each divisor and keep the cheapest.

The picture below does this for 6 letters. Copying 4 or 5 letters never lands on a length up to 6, so they have no row. Watch the last column: going through 2 or 3 letters beats pasting single letters.

<figure data-figure="every-copy"></figure>

It is correct, because the best last copy is one of those divisors, and every divisor is tried. Filling a table of smaller answers like this is called dynamic programming.

Each length checks every shorter one, so this is O(n²) time. The table takes O(n) space.

## Undo the shortest jump first

Each box in the table is one jump added to the best answer for a shorter screen. Follow that back to one letter, and the answer is a sum of jumps. For 6 letters it is 2 + 3 = 5. So which jumps are cheapest?

A long jump can be cut into two shorter ones, and cutting never costs more. The picture shows why, for 12 letters.

<figure data-figure="cut"></figure>

This holds for any `a` and `b` of at least 2. Cutting saves `a × b − a − b` steps, which equals `(a − 1)(b − 1) − 1`. Both brackets are at least 1, so the saving is never negative.

So cut every jump until it can't be cut again. The jumps still multiply to `n`, and none of them splits further. Those are the prime factors of `n`, and the answer is their sum.

To find them, work backwards from `n`. Try each `d` from 2 up. While `d` divides what is left, pay `d` steps and divide by it. The first `d` that fits is always prime, because its own factors were tried before it.

Watch the blue part below. It is the screen we still have to explain.

<figure data-figure="last-jump"></figure>

This needs no table, so space is O(1). But when `n` is prime, nothing fits until `d` reaches `n` itself. That is O(n) time.

## Add up the prime factors

Most of that search is wasted, because we can stop early. In the last step of the picture, 3 letters are left. There was no need to try 3.

If what is left split in two, its smaller part would be at most its square root. We have already divided out everything smaller than `d`. So once `d × d` is larger than what is left, it can't split. It is one last jump, and we add it as it is. Here 3 × 3 is more than 3, so we stop and add 3.

Finding factors this way is called trial division.

### The traps

Don't lose the leftover. For `n = 7` the loop never divides anything, and all 7 steps come from it. When `n` is 1 nothing is left, so the answer is 0.

Add the factors, don't count them. For `n = 8` there are three factors, all 2, but the answer is 6.

Try every `d`, not only 2 and 3. For `n = 25` neither divides it, so that shortcut pays 25 steps. Two jumps of times 5 cost only 10.

### Cost

The loop runs only while `d × d` is at most what is left, so `d` never passes √n. The divisions add little: each one at least halves what is left, so there are at most log₂ n. Together that is O(√n) time. Only three numbers are kept, so space is O(1).
