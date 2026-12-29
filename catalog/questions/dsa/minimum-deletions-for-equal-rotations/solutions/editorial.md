## Two digits at a time

The rule talks about rotations, but we have to choose digits. It isn't clear which digits a good string keeps.

We could try every set of deletions and compare the two rotations each time. That is correct, but `n` digits have 2ⁿ sets of deletions. Even 40 digits have about a trillion. So first find out what a passing string looks like.

### What a passing string looks like

Put the digits on a circle, so the last one is followed by the first. Rotating left puts under each digit the one after it. Rotating right puts under it the one before it.

So the rotations are equal exactly when every digit has the same digit on both sides. The picture below checks this on `10101`, then with the last digit deleted.

<figure data-figure="neighbours"></figure>

If both neighbours of every digit match, then digits two places apart are equal. Only two shapes do that:

- **One digit repeated,** such as `2222`. Any length works.
- **Two digits taking turns,** such as `1010`. The length must be even. With an odd length, the first and last digits are the same digit, and they are neighbours on the circle. In `10101` that breaks both ends.

### Find the longest of each

For one digit repeated, keep every copy of the most common digit.

For two digits taking turns, suppose someone told us which two. Delete all the others and read what is left from the left. Keep a digit when it differs from the last one kept, and skip it when it is the same. If the number kept is odd, drop one.

Nobody tells us the two digits, but there are only ten digits. That makes 45 choices at most, so try them all.

The picture below does this for `133213`. Watch the second 3 in the row for 1 and 3: it repeats the 3 before it, so it is crossed out.

<figure data-figure="pair-scan"></figure>

The row for 1 and 3 keeps `1313`, four digits. The other rows keep two each, and the three 3s alone keep three. So the answer is 6 − 4 = 2.

### Why nothing is missed

Every passing string has one of the two shapes, and we try every digit and every two digits.

Skipping a repeat loses nothing. Equal digits that touch, once the others are gone, can give at most one turn between them. The scan takes exactly one from each such block, so no string of turns is longer.

### Where it goes wrong

- Keeping only the most common digit returns 2 on `2323`, where the answer is 0. The whole string already takes turns.
- Forgetting to make the length even returns 0 on `101`, where the answer is 1.
- Forgetting the single digit returns 4 on `2222`, where the answer is 0. There is no second digit to take turns with.

### Cost

There are at most 45 choices of two digits, and each scan reads the string once. The 45 doesn't grow with the string, so the time is O(n), about 4.5 million steps for 100,000 digits. The Python code lists the places of the two digits before it scans them, which takes O(n) space. The other languages skip the other digits as they read, so they need only O(1).
