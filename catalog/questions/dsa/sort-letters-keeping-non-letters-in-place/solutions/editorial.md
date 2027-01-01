## Look for the next letter each time

The letters must move, but the digits and symbols between them must not. Sorting the whole string would move everything.

So go through the letter positions one at a time and ask which letter belongs there. Uppercase letters have smaller character codes than lowercase ones: `A` to `Z` are 65 to 90, and `a` to `z` are 97 to 122. So the answer has its letters in code order. The letter that comes next is always the one with the smallest code left.

Look through every letter from this position to the end, find the smallest, and swap it in. Skip anything that isn't a letter.

The picture below runs this on the fourth example, `b3bC-aA`. Watch the bracket: it is the part we read to fill one position.

<figure data-figure="swap-in"></figure>

It is correct, because each position gets the smallest letter left, and no digit or symbol is ever swapped. But the same letters are read again for every position. For 100,000 letters that is about 5 billion looks. That is O(n²) time, which is too slow. The characters are kept in an array, so it takes O(n) space.

## Sort each case group, then refill

All that searching answers one question again and again: which letter is next? Sorting the letters once answers it for every position.

First, lift the letters out. Uppercase always comes before lowercase, so keep a group for each case. Digits and symbols join neither group.

<figure data-figure="gather"></figure>

Now sort each group and join them, uppercase first. This gives `letters`, the whole answer without its digits and symbols.

Then walk the string once more. At a letter position, write the next unused letter. At anything else, move on. Watch the top row below: a letter is crossed out only when a letter position takes it.

<figure data-figure="refill"></figure>

### Why it is correct

Each letter came from one letter position, so `letters` has exactly one for each. It runs out just as the last letter position is filled. The positions are filled from left to right, so the letters keep their sorted order. A character that isn't a letter is never written over.

Three slips break this:

- Sorting the letters with case ignored. On `s = "a-A"`, `a` and `A` count as equal and nothing moves. The answer is `A-a`.
- Sorting the whole string. On `s = "a1a1a"` that gives `11aaa`, but the string should come back unchanged.
- Joining the lowercase group first. On `s = "aA"` that gives `aA`, but the answer is `Aa`.

One sort of all the letters by character code works too, because the codes already put uppercase first. Two groups say the rule out loud.

### Cost

Gathering and refilling take one pass each. Sorting up to `n` letters takes O(n log n) time, and that is the largest part. The groups and the new string take O(n) space.

There are only 52 different letters, so we could count each one instead of sorting. Writing them back from the counts makes it O(n) time. That is called counting sort. For 100,000 characters the plain sort is already fast, and it is shorter to write.
