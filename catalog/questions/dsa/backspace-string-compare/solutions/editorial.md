## Type both strings out

A `#` deletes a letter, and several in a row delete several. So you can't tell from a letter alone whether it stays. In `ab##cd#`, only `c` is left.

The simplest way copies the editor. Read a string from left to right and keep its text in a list. A letter joins the end. A `#` takes off the last letter, if there is one. A list that we add to and take from at one end is called a stack.

The picture below types `ab##cd#` and then `#c`. Watch the two `#` in a row: the first deletes `b`, and the second deletes `a`.

<figure data-figure="type-out"></figure>

It is correct, because it does exactly what the editor does. With `n` and `m` characters in the two strings, each key costs constant work, so this takes O(n + m) time. But we keep a copy of each text, which takes O(n + m) space.

## Compare from the end, skipping erased letters

The copy is there because a letter we read may still be deleted by a later `#`. Reading from the left, we only learn that when the `#` arrives.

A `#` only erases letters to its left. So read from the right instead, and we meet every `#` before the letter it erases. One count says how many `#` are still owed a letter:

1. On a `#`, add one to the count.
2. On a letter with the count above zero, the letter is erased. Take one off the count.
3. On a letter with the count at zero, the letter is kept.

The first kept letter from the right is the last letter of the text. So find the next kept letter in each string and compare the two. If they are the same, move left in both and repeat. Two positions that walk like this are called two pointers.

The picture below walks the same two strings. Watch the boxes at the bottom: a letter reached while a `#` waits there is crossed out.

<figure data-figure="from-the-end"></figure>

### When to stop

If two kept letters differ, the texts differ at that place, so the answer is `false`. If both strings run out together, every letter had a match, so the answer is `true`.

If only one string runs out, the other text still has a letter, so the answer is `false`. It is easy to return `true` there by mistake. The picture below shows it on `xb` and `#b`.

<figure data-figure="one-runs-out"></figure>

### Why it is correct

A backspace deletes the nearest letter to its left that is still there. Reading from the right, that is the next letter we reach that no other `#` has taken. So the count erases as many letters as the editor does, and the same ones. A `#` still owed a letter at the left end had an empty editor, so it does nothing.

### The trap: several backspaces in a row

It is tempting to skip one character at each `#`. In `ab##c`, that makes the last `#` skip the other `#`, and `b` stays by mistake. The count waits until both `#` have been read, and then erases `b` and `a`.

### Cost

Each position moves left only, so every character is read at most once: O(n + m) time. We store two positions and one count, so it is O(1) space.
