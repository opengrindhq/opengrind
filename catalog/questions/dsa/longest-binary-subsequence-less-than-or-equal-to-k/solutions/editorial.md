## Smallest value for each length

Every character we keep adds 1 to the length. But it also doubles every 1 in front of it. So a character that looks cheap alone can be costly once others follow.

The plainest way tries every subsequence. Each character is kept or dropped, so `n` characters give 2ⁿ choices. With 1,000 characters that never finishes.

Most of those choices can be thrown away. Read the string from the right, so each new character goes in front of the ones already kept. A `0` in front adds nothing. A `1` in front of `c` kept characters adds 2^c, whichever characters they are.

So among choices of the same length, only the one with the smallest value matters. It stays the smallest whatever we put in front. We need one number for each length.

The picture below uses `s = "101101"` with `k = 5`. Each row is the one above after reading one more character. A box compares two values. One is the box above it, which drops the new character. The other is the box above and one place left, plus what the new character adds. The smaller one wins.

<figure data-figure="lengths"></figure>

This is dynamic programming: each row is built only from the row before. The code keeps one row and fills it from the longest length down. Going up through all the lengths would read a box already changed in this step, and use one character twice. Then on `s = "10111"` with `k = 5` it returns 5, but the answer is 3.

There are up to `n` lengths for each of `n` characters. That is O(n²) time and O(n) space.

## Walk from the end, keeping every zero

Do we need every length? It would be simpler to decide each character once and move on. The order of those decisions matters.

Reading from the left is tempting. Keep a character whenever the number still fits. The picture below shows it fall short on the same string.

<figure data-figure="front"></figure>

From the left, we don't know what a `1` will cost. Characters kept later keep doubling it.

From the right, we do know. A `1` with `c` kept characters after it is worth exactly 2^c, and nothing we do further left changes that. So walk from the right and count what is kept:

- Keep every `0`. It adds length and no value.
- Keep a `1` only if the value so far plus its worth is at most `k`.

Watch the row "a one is worth" below. It doubles after each kept character and stays put after a dropped one.

<figure data-figure="walk"></figure>

### Why nothing longer exists

Is keeping a `0` always right? It does double the 1s we keep in front of it. Suppose a best answer leaves out some `0`.

- With no kept `1` in front of it, adding the `0` costs nothing.
- Otherwise, drop the first kept `1` and add the `0` instead. The length is the same. The dropped `1` was worth more than all the characters after it together, so doubling some of those can't cost more than we saved.

So some best answer keeps every `0`. What is left is how many 1s fit. The ones furthest right are the cheapest, and the walk takes those first. This is a greedy choice, made safe by the swap above.

### Two traps

A `1` that doesn't fit is no reason to stop. Zeros further left are still free. On `s = "0001011"` with `k = 2`, stopping there returns 1, but the answer is 5.

The worth of a `1` counts all the characters kept after it, zeros too. Counting only the 1s returns 2 on `s = "10"` with `k = 1`. The value of `10` is 2, so the answer is 1.

### Cost

Each character is looked at once, so this is O(n) time. We store a count and a value, so it is O(1) space.

The worth can grow to 2^999 in a long string, far past a normal integer. The code stops growing it at 2^31, which is already more than any `k`.
