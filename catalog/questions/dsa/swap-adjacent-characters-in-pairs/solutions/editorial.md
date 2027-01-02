## Swap each pair in one pass

Swapping two letters is easy. The care goes into two places: never touching a letter twice, and knowing what to do when the last one has no partner.

### The direct way, and its cost

Take the first pair, and build a new string with those two letters swapped. Then do the same for the second pair, and so on. This is correct.

But every swap copies the whole string to change two letters. For `n` letters there are about n/2 swaps, and each copies `n` letters. The time is O(n²). For 100,000 letters that is about 5 billion letters copied.

### One list, one pass

The pairs don't share any letters. So a swap in one pair can't disturb another, and nothing has to be copied in between. Turn the string into a list of letters once, swap inside that list, and join it at the end. Only the copying is saved, but it was nearly all of the work.

Let `i` stand on the first letter of a pair. Its partner is at `i + 1`. Swap the two, then add 2 to `i`, which puts it on the first letter of the next pair.

The picture below runs this on `qwerty`. Watch the two colours change places, and then watch `i` move past both.

<figure data-figure="pairs"></figure>

### Why it is correct

The pairs start at places 0, 2, 4 and so on, and `i` visits exactly those places. Each swap puts both letters of a pair where the question wants them. No later step touches those two places, so they stay right.

Adding only 1 to `i` breaks this. The letter that just moved right would be swapped again, and the first letter would be carried all the way to the end. On `qwerty` that gives `wertyq`, not `wqreyt`.

### The last letter of an odd length

The loop runs only while `i + 1` is still inside the string. With an odd length, the last letter has no partner, so the loop stops before it. It is already in the list, so it stays where it was.

A version that builds its output from the pairs alone must add that letter itself. The picture below shows what happens on `hello` when it forgets.

<figure data-figure="dropped-last"></figure>

The same check covers the short strings. With one letter, or none, there is no `i + 1` to swap with. The loop never runs, and the string comes back as it was.

### Cost

There are `n // 2` swaps, and each takes a fixed amount of work. Making the list and joining it take one step per letter. The time is O(n).

The list holds `n` letters, so the space is O(n). Python, Java and JavaScript need it because their strings can't be changed. C++ can change the string directly, and there the only copy is the one the function receives.
