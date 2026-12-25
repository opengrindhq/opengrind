## Read left to right, one letter at a time

A digit does not tell you what it is. The `2` in `25#4` starts a code, while the `2` in `1123` is a letter on its own.

### The simple way

Work one letter at a time. Replace every `26#` in the string with `z`, then every `25#` with `y`, and so on down to `10#`. Only single digits are left after that, so replace those too. The codes must go first, because replacing digits first would break them apart.

This is correct, and it takes 26 passes over the string, one for each letter. The number of passes never grows, so the time is still O(n). We can do better by a fixed amount: read every letter in one pass.

### Why the number is not enough

To read in one pass, we must know at each digit whether it starts a code. A tempting rule is to join two digits whenever they make a number from 10 to 26. The picture below runs that rule on `1123`.

<figure data-figure="joined"></figure>

The number fits, but that proves nothing. Only a hash says that two digits belong together.

### Look two places ahead

A code is two digits and then a hash. So if a code starts here, its hash is exactly two places ahead. That one character decides.

- It is a hash: read the two digits as one letter, and move three places.
- It is anything else, or the string has ended: read one digit, and move one place.

In the picture below, watch the `look` marker. It settles each letter before the letter is read.

<figure data-figure="walk"></figure>

Now the string that broke the first rule. No look finds a hash, so no digits are joined.

<figure data-figure="no-hash"></figure>

### Why it never misreads

We always stand on the first character of a letter. That is true at the start. After each letter we move past exactly the characters it used, so it stays true.

A hash two places ahead can't belong to a later letter. It comes straight after its own two digits, and those are the ones we are on. And if there is no hash, no code can start here. Take `126#`: two places ahead of the `1` is a `6`, so the `1` is `a`. Then `26#` is `z`.

### Two mistakes

**Moving one place after a code.** The code's digits are then read again. The picture below shows it on `16#9`, in a version that reads from the right.

<figure data-figure="read-again"></figure>

**Looking past the end.** On `9` there is nothing two places ahead. Check that the place exists before you read it.

### Cost

Each character is read at most a few times, and `i` only moves forward. So the time is O(n) for a string of `n` characters. The word has at most `n` letters, so the space is O(n), all of it for the answer.
