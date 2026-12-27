## Keep the text in one string

Every edit happens at the cursor, and the cursor is often in the middle of the text. So letters sit on both sides of the change.

The simplest editor keeps the whole text in one string. A number, `cursor`, says how many letters are on the left side. A cursor move only changes that number, and stops at 0 or at the end of the text.

An edit is harder. A string has no room in the middle for new letters. So we cut it at the cursor, and build a new string from the letters before, the added text and the letters after.

The picture below runs the fourth example. Watch the orange letters: they didn't change, but the edit had to copy them.

<figure data-figure="one-string"></figure>

Every answer is right. But an edit copies the whole text, even to add one letter. That is O(n) time for a text of `n` letters.

There can be 20,000 calls, each adding up to 40 letters. So the text can grow to 800,000 letters, and the calls would copy about 8 billion letters in total. The space is O(n).

## Keep the text on each side of the cursor

No call needs the letters far from the cursor. Adding, deleting and moving all happen right next to it.

So split the text at the cursor and keep the two sides apart. Each side is a list with its nearest letter at the end, because adding or removing at the end of a list is cheap. A list used only at one end is a stack.

A move of one step now carries one letter across. The picture below shows the moves of the first example. Watch the order in which letters cross, and the order in which they come back.

<figure data-figure="crossing"></figure>

The next picture runs the fourth example again, one call per step. Compare it with the picture of the single string: `add_text("ab")` copied three old letters there, and touches none here.

<figure data-figure="two-stacks"></figure>

### Why it's correct

Read the left stack from the bottom up, then the right stack from the top down. That is always the text, with the cursor between them.

Adding and deleting change only the top of the left stack, which is the spot just before the cursor. A move takes the letter on one side of the cursor and puts it on the other side. It was the nearest letter before, and it is the nearest letter after. So the order of the text never changes.

A move stops when the side it takes from is empty. That is the front or the end of the text.

### The last ten letters

A move returns at most ten letters. Returning the whole left side passes every short test, then fails on a longer text. The picture below shows it with 16 letters.

<figure data-figure="whole-side"></figure>

Two more slips are easy to make:

- `delete_text(k)` returns how many letters it removed, not `k`. With `abc` before the cursor, `delete_text(40)` returns 3.
- The left list already holds its letters in text order. Taking the last ten as a slice keeps that order. Popping them one by one would give them backwards.

### Cost

A delete or a move handles at most `k` letters, so it takes O(k) time. A move also reads at most ten letters for its answer. Adding text takes time in proportion to the text added. With at most 40 of each, no call does more than a few dozen small steps, however long the text is.

Each letter is in exactly one of the two stacks, so the space is O(n) for `n` letters.
