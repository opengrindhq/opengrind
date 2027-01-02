## Rewrite the front of the string

An operator needs a digit on each side. In the middle of the string, the left side isn't ready yet: it is the result of everything before it.

At the front there is no such problem. The first operator always sits between two plain digits. So work out those three characters, write the one digit they give in their place, and repeat. The string gets two characters shorter each time, until one digit is left.

The picture below does this on the first example. Watch the grey cells: in that step they are only copied, not used.

<figure data-figure="shrink"></figure>

It is correct, because the operators are applied in exactly the order the question asks for. The waste is the copying. A string of 99,999 characters takes 49,999 steps, and together they copy about 2.5 billion characters. That is O(n²) time. Each new string is nearly as long as the last, so it also takes O(n) space.

## Fold from the left

Look at what each step above really produced: one digit. The rest of the string never changed, so there was no need to write it again.

Everything before an operator comes to a single value, `0` or `1`. That value is all the operator needs from the characters before it. So keep that one value and move along the string, leaving the string as it is.

Start with the first digit. Then, for each operator, join the value with the digit after it:

- `A`: the value becomes `value AND digit`.
- `B`: the value becomes `value OR digit`.
- `C`: the value becomes `value XOR digit`.

The picture below walks the same example. The brace covers everything before the current operator, and the row under the string shows the value carried forward.

<figure data-figure="carry"></figure>

Going through a sequence and combining each item into one value is called a fold. Here it goes from left to right.

### Why it is correct

At the start, the value is the first digit, which is right for a string of one character. Each step applies the next operator to the value of everything before it, which is what "left to right" means. So after each step the value is right for the part read so far, and at the end for the whole string.

### The direction matters

Starting from the last digit looks just as good, but it applies the last operator first. The picture below runs that mistake on `1B0A0`.

<figure data-figure="wrong-end"></figure>

Giving AND a higher priority than OR, as most programming languages do, makes the same mistake here. It also works out `0A0` first and returns 1, where the answer is 0.

If every operator in the string is the same, both directions agree. So a test with only one kind of operator can't catch this bug.

### Cost

Each operator and digit is read once, so this is O(n) time. Only one value is kept, besides the position, so it is O(1) space.
