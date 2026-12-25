## Sort the letters by their new positions

The letters are out of order, and a list of numbers says how to put them right. The hard part is reading that list the right way round. The number at position `i` says where the letter at `i` **goes**.

So keep each letter together with its number. In `lemon`, `l` goes to position 2 and `e` goes to position 4. That makes the pairs `(2, l)`, `(4, e)` and so on. Sort the pairs by number, then read the letters from left to right.

The picture below does this for the first example. Compare the sorted positions with the small place numbers under them.

<figure data-figure="sort-then-read"></figure>

It is correct, because the new string is the letters in order of position. Sorting `n` pairs takes O(n log n) time, and the pairs take O(n) space.

But look at what the sort found. The pair with number 2 ended at place 2. We knew that before we started.

## Put each letter straight into its position

**The number given for a letter is already its slot, so write the letter there at once.** No other letter matters to it.

Make a result with `n` empty slots. For each `i`, write `s[i]` into slot `indices[i]`. Then join the slots into a string.

Watch the slots below. They fill in a jumbled order, and that is fine.

<figure data-figure="place"></figure>

### Why it's correct

Every number is from 0 to `n - 1`, so every write lands inside the result. No two numbers are the same, so no letter is written over another. That makes `n` writes into `n` different slots, and none stays empty.

### The trap: reading the list backwards

It is easy to write `out[i] = s[indices[i]]` instead. That line fetches a letter for slot `i`. The list never says which letter a slot takes.

<figure data-figure="backwards"></figure>

This slip can hide. With `[1, 0]`, or with a word that is simply reversed, both readings give the same string. The test `abc` with `[1, 2, 0]` tells them apart. The answer is `cab`, and the backwards code returns `bca`.

### Another trap: swapping in place

Could we skip the second list, and swap each letter with the one at its new position? The picture below tries that, in one pass.

<figure data-figure="swap-letters"></figure>

The letters move, but their numbers stay behind. Soon a number is used for a letter it wasn't meant for.

To repair it, swap the two numbers along with the two letters. Then stay at `i` until the number there is `i` itself, and only then move on. Each swap puts one letter in its final place, so that is still O(n) time. It changes the caller's list, so ask first.

### Cost

There is one write for each letter, so the time is O(n). The result takes O(n) space.
