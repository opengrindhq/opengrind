## Pair each guess digit with a free secret digit

Bulls are easy: compare the two strings position by position. Cows are harder, because digits repeat. If the guess has two 1s and the secret has only one, only one of them can be a cow.

The simplest way is to do the pairing by hand. Count the bulls first. Then take each other digit of the guess and look along the secret for an equal digit that is free. Free means it is not a bull and no earlier digit has used it. If there is one, mark it used and count a cow.

The picture below runs this on the fourth example, `secret = "52134"` and `guess = "12312"`. Watch the second 1 and the last 2. The secret has both digits, but neither copy is free.

<figure data-figure="pairing"></figure>

Taking the first free copy is safe. All copies of a digit are alike, so the choice never changes how many pairs that digit can make.

But each guess digit may search the whole secret. With 1,000 digits that is up to a million checks. This is O(n²) time, and O(n) space for the used marks.

## Count the leftover digits per string

The search keeps answering one question: is a copy of this digit still free? It never matters which copy. So we don't need the positions, only how many free copies each side has.

Walk the two strings together once. If the digits match, add one bull. If they differ, both digits are free. Add one to the secret's count of its digit, and one to the guess's count of its digit.

The picture below does this on the same example. Watch the bull at position 1: it changes neither row of counts.

<figure data-figure="tally"></figure>

Now settle one digit at a time. A cow takes one copy from each side, so the side with fewer copies runs out first. The number of cows for a digit is therefore the smaller of its two counts.

<figure data-figure="settle"></figure>

Digit 1 is the one to look at. The guess has two free 1s but the secret has one, so they make one pair. Counting how often each value appears like this is called frequency counting.

### Why nothing is missed

A cow never joins two different digits, so the ten digits can't affect each other. No digit can make more pairs than its smaller count. It can always make that many, too. Two free copies of a digit never sit at the same position, because that would be a bull.

Two shortcuts go wrong here:

- **Leaving the bulls in the counts.** On `secret = "1122"` and `guess = "1212"` this returns `2A4B`. The two bulls were counted again as cows. The answer is `2A2B`.
- **Only asking whether the secret has the digit.** On `secret = "1234"` and `guess = "1111"` this returns `1A3B`. The secret's only 1 is already a bull, so the answer is `1A0B`.

### Cost

The walk does constant work at each position, and settling takes ten more steps. That is O(n) time. The counts are two rows of ten numbers, however long the strings are, so it is O(1) space.
