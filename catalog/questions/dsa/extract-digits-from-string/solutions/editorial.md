## Delete everything else

Telling a digit from a letter is easy. What matters is how the answer gets built.

The direct way is to remove what we don't want. Read from the left. Step past a digit. Delete anything else, which closes the gap by moving every later character one place left.

The picture below does this on `a1b2c3`. Watch the last column of the grid: the `3` moves three times before we even read it.

<figure data-figure="delete-in-place"></figure>

It is correct, but it moves the same characters again and again. Take 100,000 letters with no digit. The first deletion moves 99,999 characters, the next 99,998, and so on. That is about 5 billion moves, or O(n²) time. The changed copy takes O(n) space.

There is a trap here too. After a deletion, the next character slides into the place we just read. Step forward then, and it is never read. On `No digits here!` that slip returns `odgt ee` instead of an empty string.

## Keep the digit characters

Whether a character stays depends on that character alone. So nothing has to move: read the string once, and add each digit to the end of a new string, `out`.

How do we test for a digit? A computer stores each character as a number, its code. The codes of `0` to `9` come one after another, with nothing else between them. So one range test is enough: `'0' <= ch <= '9'`. Letters come after `9`. Spaces, tabs and newlines come before `0`, and symbols fall on both sides.

The picture below runs this on `a1b2c3`. Watch where each character falls in the middle row.

<figure data-figure="range-test"></figure>

### Why it is correct

Every character is tested exactly once. The range holds all ten digits and nothing else, so no digit is missed and nothing wrong gets in. We add each digit at the end, so they stay in the order we read them.

The next picture uses `0 1 2`. Its spaces fall before the range, and its `0` is the first digit of the range.

<figure data-figure="with-spaces"></figure>

A string with no digits needs no special case. Nothing is added, and `out` is the empty string.

### Two near misses

The first writes `<` instead of `<=` at the top of the range. Then `9` is left out. On `x9y9` it returns an empty string, but the answer is `99`.

<figure data-figure="nine-lost"></figure>

The second builds an integer: times ten, plus the next digit. An integer has no zeros at its front, so `0 1 2` gives `12`, not `012`. A string with no digits gives `0`, not an empty string.

<figure data-figure="zero-lost"></figure>

### Cost

Each of the `n` characters is read once and compared at most twice, so the time is O(n). `out` can hold every character when `s` is all digits, so the space is O(n). Keeping some items and skipping the rest in one pass is called filtering.
