## Insert one space at a time

Putting one space into a string is easy. The second one is harder, because the first has moved every character after it.

Suppose we forget that, and insert each space at its position as given. The picture below does this on `s = "pizza"` with positions 1, 2 and 4. Watch which character the second space lands before.

<figure data-figure="wrong-place"></figure>

A position counts characters in `s`, and the growing string no longer matches `s`. The fix is a small sum. The spaces already in stand to the left, because the positions come in increasing order. Each of them moved the character one box to the right. So insert at the position plus the number of spaces already in.

<figure data-figure="insert"></figure>

Every space now lands in the right place. The slow part is the copying. A string keeps its characters side by side, so a new one in the middle means moving or rewriting the ones after it. Our code writes the whole string again for each space.

Call the length of the string n and the number of positions k. That is k copies of at least n characters each, so O(n · k) time. With both at 300,000, that is at least 90 billion characters. The newest copy takes O(n + k) space.

## Build the result in one pass

The trouble came from changing the string that the positions count in. So leave `s` alone, and write the result as a new list of characters. Then position 4 means the same character from start to finish, and there is no sum to do.

The positions are sorted, so we also know which one comes next. Read `s` from left to right with `i`, and keep a second index `p` on the first position not yet used. If that position equals `i`, write a space and move `p` on. Then write the character, whether or not it got a space.

The picture below runs this on the same string. Watch the result: every box is written once and stays where it is.

<figure data-figure="one-pass"></figure>

Two indexes moving in the same direction, one in each list, is a form of two pointers.

### Why no space is missed

At each step, `p` is on the smallest position not yet used. Every smaller one was used when `i` reached it. So if the position at `p` is not `i`, it is further right, and `i` will reach it later. No position is past the last character of `s`, so `i` reaches them all.

The positions strictly increase, so no character gets two spaces. Positions next to each other, such as 1 and 2, still have one character between their spaces.

### The two ends

Position 0 asks for a space before the first character. It is tempting to drop it, because the result would then start with a space. On `s = "xyz"` with positions 0 and 2, that returns `"xy z"`, but the answer is `" xy z"`.

At the other end, `p` can run out of positions before `i` runs out of characters. Then we must stop comparing but keep writing. The picture below shows both on `s = "abcabc"` with positions 0 and 3.

<figure data-figure="edges"></figure>

A space can go before the last character, as with the `a` of `pizza`, but never after it, because no position names the place past the end.

### Cost

Each character is written once and each position is used once. That is O(n + k) time, at most 600,000 boxes written at the limits. The result holds n + k characters, so the space is O(n + k).

Collect the characters in a list, or in your language's string builder, and join them at the end. Adding to a plain string inside the loop may copy it every time, which brings back the cost of the first approach.
