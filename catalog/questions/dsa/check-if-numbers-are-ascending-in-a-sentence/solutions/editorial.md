## Collect the numbers, then check neighbours

The check itself is easy: is this number bigger than the one before it? The trouble is that words stand between the numbers, so the number before is rarely the token before.

The simplest fix is to take the words out first. Split the sentence on its spaces. Turn each token made of digits into a number and add it to a list. In that list, the number before is always the left neighbour.

Then walk the list from its second number. If one is not bigger than its left neighbour, the answer is `false`. The picture below starts once the list is full, on the fourth example.

<figure data-figure="collect"></figure>

Look at the last step. The 5 settles the answer, yet the 12 had already been read and stored. This version always reads the whole sentence before it checks anything.

It takes O(n) time for a sentence of `n` characters, and O(n) space for the tokens and the list.

## Compare each number with the one before

Each check uses two numbers: the new one and the one just before it. Everything older has done its job. So we don't need the list. One variable, `previous`, is enough, and we can check each number as we reach it.

Read the tokens from left to right:

- A word changes nothing. `previous` stays as it was.
- A number that is not bigger than `previous` ends the walk with `false`.
- Any other number becomes the new `previous`.

The first number has nothing before it. Starting `previous` at -1 handles that, because every number in the sentence is bigger.

The picture below runs this on the same example. Watch the box `previous` stay still while a word goes by.

<figure data-figure="one-walk"></figure>

This time the walk stops at the 5. The 12 is never looked at.

If no number fails, the walk reaches the end and the answer is `true`. The next picture shows that on `x 9 y 10`.

<figure data-figure="climb"></figure>

### Why it's correct

`previous` always holds the last number read, however many words have passed since. So every number is compared with exactly the number before it, and no pair of neighbours is missed. One failed pair makes the answer `false`, so stopping there is safe.

### Two easy mistakes

**Letting a tie pass.** The test must be `value <= previous`, not `value < previous`. On `tall 3 wide 3 and 8` the second 3 is not bigger than the first, so the answer is `false`.

**Comparing the tokens as text.** Text is compared one character at a time, from the left. The picture below makes that mistake on `x 9 y 10`.

<figure data-figure="as-text"></figure>

Turn each token into a number before comparing it.

### Cost

Each character is read a fixed number of times, so this is O(n) time. Splitting the sentence makes a copy of it, which is O(n) space. Beyond that copy, only one number is kept. Reading `s` one character at a time, and building each number digit by digit, would bring the space down to O(1).
