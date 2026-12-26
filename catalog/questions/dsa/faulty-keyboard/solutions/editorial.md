## Track the direction, reverse once at the end

A normal key is cheap: it adds one letter. The faulty key is not, because it moves every letter on the screen.

The simplest way does what the keyboard does. Keep the screen as a string, and reverse it on every press of `i`. The picture below types `abicdi` this way. Watch the orange rows, where a press writes the whole screen again.

<figure data-figure="rewrite"></figure>

This is correct. Its worst case is half letters, then half presses. For 100 keys that is 50 presses of 50 letters each, or 2,500 letters written. That is still fast here. But the work grows as O(n²), so ten times the keys means a hundred times the work.

### A press only changes where to read from

A reversed screen holds the same letters, read from the other end. So we don't have to move them. We can store the letters in `text` and remember which way to read it.

One flag, `flipped`, is enough:

- **False:** the screen is `text` read from left to right. The screen ends at the right end of `text`, so a new letter goes there.
- **True:** the screen is `text` read from right to left. The screen ends at the left end of `text`, so a new letter goes there.

A press switches the flag and touches no letter. The picture below types `abicdi` again. After each step, read `text` in the flag's direction and compare it with the newest screen in the bottom row.

<figure data-figure="two-ends"></figure>

`text` has to take letters at both ends. A deque, a list you can add to at either end, does that in one step.

### Reverse once, at the end

After the last key, the flag says how to read `text`. If it is false, `text` is the answer. If it is true, `text` is the screen backwards, so reverse it once. The picture below ends that way, on `dgiyrn`.

<figure data-figure="last-reversal"></figure>

### Why it never goes wrong

Before every key, reading `text` in the flag's direction gives the screen. It holds at the start, when both are empty. A letter goes to the end where that reading stops, so it is last on the screen, as it should be. A press changes the direction of reading, which is a reversal. So it still holds after the last key.

### Two mistakes to avoid

**Forgetting the last reversal.** On `oiiiiia`, five presses leave the flag true. `text` is `ao`, but the screen shows `oa`. With an even number of presses the mistake stays hidden.

**Reversing only the newest letters.** A press reverses the whole screen, including letters typed before an earlier press. The picture below shows two letters left behind on `abicdi`.

<figure data-figure="newest-only"></figure>

### Cost

Each key takes one step, and the last reversal passes over `text` once. That is O(n) time. `text` can hold every key, so the space is O(n).

JavaScript has no built-in deque. Its solution uses `unshift` on an array, which may move the letters already there. At 100 keys that makes no difference.
