## One pass over the string

A letter that suits one question mark, or mark for short, can clash with the next one. So it is natural to worry that an early choice will leave a later mark with nothing to take.

The simplest way is to try every filling and keep one without repeats. Each mark has 26 choices, so 10 marks already make about 141 trillion fillings. With 100 marks, this never ends.

But look at one mark. It has at most two neighbours, and each rules out one letter at most. **So among a, b and c, at least one letter is always left.** The other 23 letters are never needed. The picture below shows the hardest case, where the two neighbours rule out different letters.

<figure data-figure="one-mark"></figure>

No earlier choice can break this. So we can go from left to right, fill each mark once, and never come back to it.

At each mark:

1. Read the character before it. If there is one, it is a letter by now, so rule that letter out.
2. Read the character after it. If it is a letter, rule it out too. If it is still a mark, it rules out nothing.
3. Take the first of a, b and c that is left.

The picture below fills two marks side by side. Watch the second one: the character before it was a mark, and now it holds a letter.

<figure data-figure="fill"></figure>

Taking a choice that is safe now and never undoing it is called a greedy algorithm.

### Why no repeat is left

Take any two neighbours in the result. If both are given letters, the question promises they differ. Otherwise, look at whichever mark of the two was filled last. The other character was already a letter then, so the mark avoided it. Neither changes afterwards.

A mark at either end of the string has only one neighbour, and a string of one mark has none. Fewer neighbours rule out fewer letters, so these cases are easier.

### Three ways to go wrong

**Read neighbours from the filled string, not the given one.** In the picture below, the second mark looks at the given string and never sees the letter just written.

<figure data-figure="given-string"></figure>

**Read both sides.** On `"?a"`, a version that reads only the character before the mark sees nothing there. It takes a, and the result is `"aa"`.

**Try three letters.** On `"a?b"`, a version that tries only a and b has nothing left for the mark.

### Cost

Each character is visited once, and each mark tries at most three letters. For a string of `n` characters, the time is O(n). The filled copy holds `n` characters, so the space is O(n).
