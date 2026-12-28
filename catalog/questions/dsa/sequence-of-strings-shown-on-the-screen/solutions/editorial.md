## Extend the typed prefix and step its last letter

The two keys look like they leave choices. When should we add a letter, and when should we change one? We must be sure that no other order of presses is shorter.

The simplest way is to try both keys after every press and keep the shortest way that works. But that doubles the ways to check with each press. Even `cab` takes 6 presses, so there are dozens of ways to try. We can do better by asking what each key can't do.

### Each letter has a fixed cost

Key 2 changes only the last letter. Once another letter is added, the one before it can never change. So each letter must be right before the next one begins.

A new letter always starts as `a`, because that is all Key 1 can add. Key 2 then moves it one step at a time. A letter that is `steps` past `a` therefore takes `1 + steps` presses.

The picture below counts them for `cab`. Watch the green letters: they are finished, and out of reach.

<figure data-figure="each-letter"></figure>

No letter can be made with fewer presses, and no press can work on two letters. So the total is the fewest possible, and only one order of presses reaches it.

### Write down every screen

Now the list follows. While we work on one letter, the letters before it stay the same. Call them the prefix. The screens are the prefix plus `a`, the prefix plus `b`, and so on, up to the letter we need.

That is two loops. The outer loop takes each letter of the target. The inner loop goes from `a` to that letter and adds one screen each time.

The picture below runs them on `cab`, one press at a time. Each row of the grid is one letter of the target, and it stops at the letter we need.

<figure data-figure="every-press"></figure>

Building the answer by repeating the presses like this is called simulation.

### The same last letter is not the same screen

In the row for `b`, the last letter goes through `a` again. It is tempting to think that this `a` is already listed. The picture below keeps a set of last letters and skips the ones it has seen.

<figure data-figure="lost-screens"></figure>

It returns 3 screens instead of 6, and the target itself is missing. A screen is the whole text, so `a`, `ca` and `caa` are three different screens. The target `aa` breaks this idea too.

Watch the end of the inner loop as well. It must include the target's letter. If it stops one step early, the target `a` gives an empty list.

### Cost

A letter takes at most 26 presses, so a target of `n` letters gives at most `26 × n` screens. Each screen has up to `n` letters to copy. That makes O(n²) time, and the list takes O(n²) space.

For 400 letters, the worst case is 10,400 screens with about 2 million letters in all. Every one of those letters is part of the answer, so no method can write less.
