## Try the orders of the letters in dictionary order

Every result uses each different letter once. Only the order of the letters is open, and not every order can be made. In `"cdadabc"`, no `d` comes after the only `b`, so nothing with `b` before `d` can work.

The simplest way is to try the orders as a dictionary lists them. For each one, read the string from the left and look for its letters in turn. The first order the string holds is the answer.

<figure data-figure="orders"></figure>

This is correct, because every order that comes earlier has failed. With 4 letters there are only 24 orders. With all 26 there are 26!, a number with 27 digits. For `k` different letters and `n` letters in all, the time is O(k! · n) and the space O(k).

## Keep a stack that drops bigger letters only when they return

All results are equally long, so the first place where two of them differ decides. We want small letters as far forward as possible.

Read the string once and keep the answer so far. When a new letter is smaller than the last one we kept, we'd like the bigger one to make room. **It can, if a copy of it is still ahead: drop it now, and it joins again later.** With no copy ahead it must stay, because the answer needs every letter.

So first record the last position of each letter. Then read each letter:

- If it is in the answer already, skip it.
- Otherwise, take bigger letters off the end while the one at the end has a copy ahead. Then add the new letter.

We add and remove only at the end, so the answer so far is a stack. The picture below runs this on the same string. Watch the colours: a blue letter can still come back, a green one can't. The first `a` takes off two blue letters. Later `b` meets a green `d` and must stand behind it.

<figure data-figure="one-pass"></figure>

This is usually called a monotonic stack. Here the letters don't always rise, since a green letter stays even when a smaller one follows.

### Why it is correct

**Taking off a blue letter.** Everything below it stays the same. Its place goes to a smaller letter, so every result that keeps it there comes later in the dictionary.

**Stopping at a green letter.** It can't move, so the new letter must come after it. What about a blue letter further down? It is smaller than the letter right above it. Otherwise that letter would have taken it off on arrival. Dropping it would put a bigger letter in its place.

**Skipping a letter.** Say it is on the stack and we meet it again. For the same reason, the letter above it is bigger. Moving to the later copy would let that bigger letter forward. If nothing is above it, the later copy changes nothing.

The picture below shows what happens without the look ahead. On `"bca"`, nothing may go, yet this version returns `"a"`.

<figure data-figure="lost-letters"></figure>

Two more slips are easy to make:

- **Keeping the first copy of each letter.** On `"dbcbd"` that gives `"dbc"`. The first `d` has a copy at the end, so the answer is `"bcd"`.
- **Taking off only one letter.** On `"cdadabc"`, `a` must take off both `d` and `c`. With an `if` in place of the `while`, the result is `"cadb"`, not `"adbc"`.

### Cost

One letter may take off several, but each letter read is added at most once and taken off at most once. So both passes together are O(n) time. The stack and the last positions hold at most 26 letters each, so the extra space is O(1).
