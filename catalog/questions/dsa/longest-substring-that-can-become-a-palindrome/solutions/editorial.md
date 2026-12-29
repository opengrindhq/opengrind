## Count the odd digits in every substring

One more digit can spoil a good substring, and the next can repair it. So we can't stop at the first one that fails.

The order of the digits doesn't matter, only how often each one appears. In a palindrome, digits come in pairs, one on each side. At most one digit can be left over, in the middle.

So a substring is good when at most one digit has an odd count. The simplest way is to check every substring. Fix a start, then take in one digit at a time. Each digit's count turns from even to odd, or back.

The picture below runs this on `9001`. The grid has a cell for every substring. Watch the first row: `90` fails, then the second `0` makes `900` good.

<figure data-figure="every-substring"></figure>

For the same reason, a sliding window goes wrong. It drops digits from the left as soon as a substring fails. On `80820` it returns 1, but the answer is 5.

Checking everything is correct, because no substring is skipped. But 100,000 digits have about 5 billion substrings. That is O(n²) time and O(1) space, which is too slow.

## Prefix parity with a bitmask

Read the string once, and keep the set of digits whose count so far is odd. After `9001`, that set is 9 and 1.

Now take the substring `001`. Only `9` comes before it. The picture below takes that front away.

<figure data-figure="front-cancels"></figure>

Odd minus odd is even, and so is even minus even. So a digit is odd in the substring only when it switched between odd and even since the front. The substring's odd digits are the ones where the two sets differ.

That gives the rule. A substring is good when the set before it and the set at its end are the same, or one digit apart. For each end, we want the earliest such place, because it leaves the longest substring.

So keep a map from each set to the first place it came up. For each digit read, look up the current set and the ten sets one digit apart. Take the earliest place found, and subtract it from the current place.

In the picture below, each row on the left is the set after that many digits. The same row on the right holds the substrings that start there. Watch each column: rows above the green cell differ in two or more digits, and cells below it are shorter.

<figure data-figure="running-odds"></figure>

Watch the third digit. The set 9 comes up again, and the map keeps its first place, 1. The fourth digit uses that place and finds `001`, with 3 digits. The later place would give only 1.

The set is stored in one number, one bit for each digit, called a bitmask. Reading a digit flips its bit with XOR. The set after each front of the string is its prefix parity.

### Why nothing is missed

Every substring has one place before it and one end. When we reach the end, the first place of the set before it is in the map. That place is at least as far back, so the length we measure is at least as long. It has the same odd digits, so it is good too.

The map starts with the empty set at place 0. Leave it out, and `7` returns 0 instead of 1.

Both kinds of lookup matter. Look up only the same set, and `121` returns 0, because its middle digit is odd. Look up only the ten others, and `0110` returns 3, not 4.

### Cost

Each digit costs 11 lookups, so this is O(n) time. There are ten digits, so at most 2¹⁰ = 1,024 different sets. The map never grows past that, so it is O(1) space however long the string is.
