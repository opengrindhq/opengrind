## Scan and fix clashes

A string of 1,000 letters has almost half a million substrings, and any of them could be a palindrome. One change also touches many of them at once. Trying every set of changes is hopeless, even for a short string.

### Only short palindromes matter

Take the first and last letter off a palindrome. What is left still reads the same both ways. The picture below does this to two words.

<figure data-figure="centre"></figure>

So every palindrome has a tiny one at its centre: two equal neighbours, or three letters with equal ends. If no tiny one exists, no long one can either.

That turns the task into a rule about each letter: **it must differ from the letter right before it and from the one two places before it.**

### Settle one letter at a time

Walk the string from the left and build the settled string as you go. Compare each letter with the last two settled ones.

- If it matches neither, it stays.
- If it matches one of them, something has to change. Change the letter you are on, because it is the one that could still clash with letters ahead.

The new letter must fit on both sides. It avoids the two settled letters before it and the next two letters of the string. That rules out at most four letters of 26, so one is always free.

The picture below runs this on the fourth example. Watch which letters turn orange at a clash: the new letter avoids those too, so it never starts a second clash.

<figure data-figure="walk"></figure>

The answer is the number of green letters, 3. Choosing the locally best step each time, and never going back, is called a greedy algorithm.

### Why no answer is smaller

Every change came from a clash between two letters of the original string, because a new letter never clashes. The picture below groups the letters that clashed.

<figure data-figure="at-least"></figure>

Each group is one letter that stayed, plus the letters changed because they matched it. They are all equal and at most two places apart, so only one of a group can stay in any answer. No letter is in two groups, so the forced changes add up to exactly what the pass counted.

### Two near-misses

Checking only the letter right before misses equal ends with a letter between them. On `aba` it finds no clash and returns 0, but the answer is 1.

Picking a new letter without looking ahead costs extra. On `ababab` the third letter becomes `c`, and then the fourth letter clashes. It becomes `a`, which differs from the two settled before it. But the fifth letter of the string is also `a`, so the fifth clashes too. That version returns 4, and the answer is 2.

### Cost

Each letter is compared with two others. A clash tries at most five new letters. So the pass is O(n) time. The settled string takes O(n) space.
