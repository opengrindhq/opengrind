## Take one off the front

Counting a short string by eye is easy. Code can't see the whole string at a glance, so it needs a small step to repeat.

Here is one. Take the first character off and add one to a count. When the string is empty, every character has been taken exactly once. The count is the answer.

The picture below runs this on the second example, `"a b c"`. Watch the rows under the string: each one is a new copy of what is left.

<figure data-figure="copies"></figure>

The answer is right, but the copies are wasted work. In Python, C++ and Java, taking the first character off makes a new string and copies the rest into it. Five characters cost 4 + 3 + 2 + 1 = 10 copies. A string of 100,000 costs about 5 billion.

That is O(n²) time. The copy of what is left also takes O(n) space. Computers copy blocks of text very fast, so this may still finish in the time limit. It is still far more work than the task needs.

## Count one at a time

We never needed a shorter string. We only needed to know which characters were already counted, and a position in the string tells us that.

So leave the string alone and walk along it. Start a count at 0, add one at each character, and return the count at the end.

The picture below walks the same string. Watch the spaces: each adds one, just as a letter does.

<figure data-figure="walk"></figure>

### Why it's correct

The walk visits every character once and skips none. Each visit adds exactly one, whatever the character is. So at every step the count equals the number of characters passed, and at the end that is all of them.

An empty string needs no special case. The loop never runs, and the count is still 0.

### Two ways to get it wrong

The first is to count only letters. The picture below shows that version on the same string. It returns 3, because it skips both spaces.

<figure data-figure="only-letters"></figure>

The second is to return the last position instead of the count. Positions start at 0, so the last one is always one less than the number of characters. On `"x"` that mistake returns 0, but the answer is 1.

### Cost

Each of the `n` characters takes one small step, so this is O(n) time. Only the count and the place in the string are stored, so it is O(1) extra space.

### The built-in length

In real code, call the built-in: `len(s)`, `s.size()`, `s.length()` or `s.length`. In these four languages a string stores its length, so the call takes O(1) time. Our C++, Java and JavaScript loops even use it to know where to stop. Writing the loop is practice for later questions, where each character needs more than a plain +1.
