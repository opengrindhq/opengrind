## Compare with the reversed text

A number has no first digit you can point at. Arithmetic gives you the last digit easily, but not the first.

Text does. Write `x` as text, reverse the text, and compare the two. The picture below does this for the second example, `-707`.

<figure data-figure="as-text"></figure>

It is correct, because the text holds exactly what is read, the minus sign included. A number with `d` digits takes `d` steps. The number of digits grows with the logarithm of `n`, the size of the number, so this is O(log n) time. The two texts take O(log n) space.

It works, but it builds two texts to answer one question about a number. An interviewer often asks for a version without them.

## Reverse half of the digits

Without text, we can still take digits off the end: `x % 10` is the last digit, and dividing `x` by 10 removes it. Adding each one to the end of a new number builds `x` in reverse.

Reversing all of `x` is more than we need, and the result may not fit in 32 bits: `2147483647` reversed is over 7 billion. The picture below shows why half is enough.

<figure data-figure="partners"></figure>

So move digits from the end of `x` into a new number, `half`. Stop when `x` is no longer more than `half`. The picture below runs this on `12321`. At the end, compare the boxes of `half` with the ones above them.

<figure data-figure="odd-digits"></figure>

With an even number of digits, there is no middle one to drop.

<figure data-figure="even-digits"></figure>

The code can't tell which case it is in, so it checks both: `x` equals `half`, or `x` equals `half` without its last digit. When a pair differs, both checks fail.

<figure data-figure="digits-differ"></figure>

### Two rules first

A negative number is out at once, because of its minus sign.

A number ending in zero is out too, unless it is zero itself. Its first digit would have to be zero, and no number starts with one. The loop can't find this out alone. The picture below runs it without the rule, on `2000`.

<figure data-figure="lost-zeros"></figure>

### Why it is correct

With the rules in place, `half` starts with a digit that isn't zero, so it loses none.

In a palindrome, `half` spells the front of `x`. The loop then stops with the two equal, or with only the middle digit extra in `half`.

In any other number, some pair differs. The loop may even move one digit past the middle before it stops, as on `21`. Then `x` is at least one digit shorter than `half` without its last digit, or is 0 against a number that isn't. So neither check can pass by accident.

Forgetting the second check is the common mistake. On `12321` it compares 12 with 123 and returns `false`.

### Cost

The loop moves about half of the digits, with constant work for each: O(log n) time. It keeps a few numbers, so it is O(1) space. `half` never has more than six digits, so it can't overflow.
