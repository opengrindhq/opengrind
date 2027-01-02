## Check every piece of the string

A digit can be in up to three units: itself, a pair with the digit before it, and a pair with the digit after it. That makes it easy to miss one.

The safest start is to check every piece of the string. A piece has a start and an end. It is a unit if it is one digit, or two digits that make at most 26.

The picture below does this for the first example. The grid has a cell for every piece. Its row is the start and its column is the end. Watch which pieces turn green, and where they are.

<figure data-figure="every-piece"></figure>

Nothing is missed, because every start meets every end. But `n` digits have `n × (n + 1) / 2` pieces. For 100,000 digits that is about 5 billion, which is too slow. This takes O(n²) time and O(1) space.

Most of that work is wasted. A piece of three or more digits can never be a unit, and almost all pieces are that long.

## Count digits and pairs in one pass

Only two kinds of piece can count, so look at nothing else.

Every single digit is a unit, whatever it is. So the total starts at the length of the string, with no checking at all. Then look at each pair of neighbours once, and add one when it makes at most 26.

In the picture below, the single digits are green from the start and the long pieces are crossed out. Each step settles one pair.

<figure data-figure="pairs-only"></figure>

The first picture took ten checks. This one takes three.

### Why nothing is missed

Every unit has one digit or two. The starting total covers the single digits. Every pair starts at some digit, and we check the pair at every digit that has one after it. So each unit is counted once.

Whether a pair counts depends only on its own two digits. That is why we never need to remember earlier pairs, only the total.

### The trap: jumping past a pair

It feels natural to skip both digits once a pair counts, as if they were used up. They aren't, because units may overlap. The picture below makes that mistake on the same string.

<figure data-figure="jumping"></figure>

It returns 5, but the answer is 6. Always move on by one digit.

Check the limit too: 26 counts and 27 does not.

### A question that looks the same

A well-known question asks how many ways a string of digits can be split into numbers from 1 to 26. There, each digit is used once, and every choice affects the next. Here nothing is split. For `1234` there are 3 ways to split it, but 6 units.

### Cost

There are `n - 1` pairs, and each takes constant work. That is O(n) time. We store only the total and a position, so it is O(1) space.
