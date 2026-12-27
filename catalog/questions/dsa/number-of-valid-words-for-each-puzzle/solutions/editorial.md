## Check every word against every puzzle

The rule for one word and one puzzle is easy. The hard part is the size: 100,000 words and 10,000 puzzles.

Start with the direct way. For each puzzle, go through all the words. Collect the letters of the word. It counts if the puzzle's first letter is there and no letter comes from outside the puzzle.

The picture below does this for the fourth example, which has one puzzle. Watch the two ways a word can fail.

<figure data-figure="check-words"></figure>

This is correct, because every word is checked against both rules. But the largest input makes a billion checks, and each one reads a whole word. With `w` words of up to `L` letters and `p` puzzles, the time is O(p · w · L). The space is O(L) for the letters of one word.

Most of that work repeats. Every puzzle reads the same words again. And `face` and `cafe` hold the same letters, so they always get the same answer.

## Count the words by letter set, then add up the subsets of each puzzle

A word's order and its repeated letters don't matter. Only the set of letters it uses does. So we count how many words have each set, and never look at the words again.

### Count the sets

Write a set as 26 flags, one for each letter: 1 if the letter is there, 0 if not. The flags are the bits of one whole number, with `a` as the lowest bit. A number used this way is called a bitmask. It makes a good key for a hash map, a table that finds the count for a number in one step.

Read as a binary number, each flag has a worth: `a` is 1, `b` is 2, `c` is 4, and so on. So `face` is 32 + 16 + 4 + 1 = 53. Different sets always give different numbers.

In the picture below, a tinted letter is a flag that is 1. Watch what `cafe` does.

<figure data-figure="count-sets"></figure>

### Ask for the sets a puzzle allows

Now turn the question around. Don't ask which words fit the puzzle. Ask which letter sets fit it, and look each one up.

The first letter must be in the set. Each of the other six is in or out, which gives 2⁶ = 64 sets. That is all, however many words there are.

The picture below draws the 64 sets as a grid. It stops only at the sets that some word has.

<figure data-figure="look-up-sets"></figure>

### Move from one set to the next

Call the six other letters `rest`. Start with `sub = rest`, all six in. Then `(sub - 1) & rest` gives the next set. The `&`, called bitwise AND, keeps only the bits that are 1 in both numbers. This is known as submask enumeration.

<figure data-figure="next-set"></figure>

The steps go down through every set of those letters and end at 0, the set with none of them. Each time, `sub | first` adds the first letter before the lookup.

### Why it's correct

A word that fits has exactly one letter set, and that set is one of the 64. So the word is counted once, along with every copy of it. A word that doesn't fit lacks the first letter or has a letter from outside, so its set is never looked up.

Two near-misses break it:

- Looking up `sub` without the first letter. In the fourth example that counts `head` and misses the three words that fit.
- Stopping before `sub` is 0. That skips the set with only the first letter. For the puzzle `tabcdef`, the word `tttt` is lost.

So look up first, then leave the loop if `sub` was 0. Going on from 0 would be wrong too: `(0 - 1) & rest` is `rest` again, and the loop never ends.

### Cost

Reading the words takes O(w · L) time. Each puzzle then takes 64 lookups, so the total is O(w · L + p · 2⁶). For the largest input that is 640,000 lookups in place of a billion checks. The map holds at most one entry for each word, so the space is O(w).
