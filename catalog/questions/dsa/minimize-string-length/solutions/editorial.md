## Delete the copies one by one

The two operations can be used in any order, and it isn't clear which order ends shortest.

Start by playing them out. Take the letters from left to right. If the letter at position `i` has a copy to its left, delete the nearest one. Otherwise, move on.

The picture below does this on the first example, `s = "kayak"`. The upper row is the string before the step, and the lower row is the string after it. Watch the tinted letter: it deletes a copy and is still there afterwards.

<figure data-figure="delete-copies"></figure>

At the end, no letter has a copy to its left, so every letter is there once. No operation can delete anything from such a string.

Each deletion takes out one letter and shifts every letter after it. With up to `n - 1` deletions, that is O(n²) time. The working copy of the string takes O(n) space.

With at most 100 letters, this is fast enough. But the steps show that we never needed to delete anything.

## Count the different letters

Look at one letter on its own. While it has two copies or more, one can delete another. When only one copy is left, nothing can delete it: an operation removes *another* copy of the chosen letter, never the chosen one.

So every letter in the input ends with exactly one copy, whatever the order. The shortest length is the number of different letters.

To count them, put each letter in a set. A set is a collection that holds each value once, so adding a letter it already has changes nothing.

The picture below walks the same string. A new letter joins the set and adds 1 to the count. A letter the set already holds is crossed out, because it is a copy that can be deleted.

<figure data-figure="count-letters"></figure>

### Why it can't be shorter

Two things must hold. We can reach this length, because any letter with two copies still allows a deletion. We can't go below it, because no letter can lose its last copy.

The copies don't have to sit side by side. "Nearest" means the closest copy, with any other letters between. Counting runs of equal neighbours gets this wrong: `"abab"` has 4 runs, but the answer is 2.

Two copies don't cancel each other out either. One deletes the other and stays. On `"abab"`, removing letters in pairs would leave 0.

### Cost

Each letter is added to the set once, in constant time on average, so this is O(n) time. The set never holds more than the 26 letters of the alphabet, so it is O(1) space.
