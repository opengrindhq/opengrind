## Try every largest letter and both sides

Each pick makes two choices: which letter to take, and which side to keep. A short side can beat a long one, so neither choice is obvious.

Start with the letter. Strings are compared from the front, so the first letter decides first. An answer that starts with the largest letter in the window beats every answer that doesn't. So only the largest letter can come first.

That letter may appear several times. Each copy leaves different sides, so try them all. Then try both sides. Each side is a smaller window with the same question, so the function calls itself on it. The larger result goes after the letter we took.

Step through the picture, which runs `bcac`. Each step takes one letter of the purple piece. The blue pieces are the sides it left, already solved. Watch the last `c`: it builds more than the first one.

<figure data-figure="both-sides"></figure>

Nothing is missed, because every pick that could come first is tried, with both of its sides. But the two orange pairs were each solved twice. When all the letters are equal, every one of them is a largest letter, and the repeats take over. Each extra letter then triples the calls. That is O(3^n) time, far too slow for 100 equal letters. Space is O(n²), for the pieces held by calls that are still open.

## Best answer for each window

The best string from a window depends only on where the window starts and ends. It doesn't matter which picks led there. So solve each window once and remember its string.

Give every window a box. Before solving a window, look in its box. If the box is filled, read it. This is recursion with memoization, and because the windows are ranges of positions, it is also called interval dynamic programming.

Step through the picture, on the same string. The row of a box is where its window starts, and the column is where it ends. The purple letter is the one taken. The blue letters are the sides it leaves, and the blue boxes hold what those sides build.

<figure data-figure="boxes"></figure>

Watch the window `bca`. Both of its sides were solved earlier, so it only reads two boxes. Five of the ten boxes stay empty, because taking a largest letter never leaves those windows.

### Why it's correct

For one window, we try every letter that can come first. After that letter, the rest must come from one of the two sides. Each side's box holds the largest string it can build, so the larger box is the best way to finish. An empty side builds the empty string.

Two shortcuts fail:

- **Taking only the first copy of the largest letter.** On `bcac` that gives `cca`, but the last `c` leads to `ccb`.
- **Keeping the longer side.** In `acb`, the sides of `c` are equally long. Keeping the `a` gives `ca`, while keeping the `b` gives `cb`. Compare what the sides build, not how long they are.

### Cost

There are about n²/2 windows. Each tries at most `n` letters, and each try builds and compares strings of up to `n` letters. That is O(n⁴) time in the worst case, when all letters are equal. Each box can hold up to `n` letters, so space is O(n³). With `n` at most 100, both are small enough.
