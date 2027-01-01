## Pair each guess colour with a free original colour

Exact matches are easy: compare the two strings position by position. The 1-point matches are harder, because colours repeat and each original character can be used only once.

The simplest way is to pair them by hand. Take the guess one position at a time. An exact match scores 2. For any other guess colour, look along the original for the same colour, still free. Free means it is not an exact match, and no earlier guess colour has used it. If there is one, mark it used and add 1 point.

The picture below runs this on `original = "GRYG"` and `guess = "RRGY"`. Watch the first R of the guess. The original has an R, but it isn't free.

<figure data-figure="pairing"></figure>

Taking the first free copy is safe. Copies of a colour are alike, so the choice never changes how many of them can pair up.

Each guess colour may search the whole original. For strings of length n that is O(n²) time, and O(n) space for the used marks. With four positions it is at most 16 checks, so speed isn't the problem. But the used marks and the inner loop are easy to get wrong.

## Score exact matches, then count leftovers

Each search asks one thing: is a copy of this colour still free? It doesn't matter where the copy is. So one count for each colour is enough, and no search is needed.

Use two passes. The first pass scores 2 for every exact match. At every other position, the original's colour is free, so add one to its count.

The second pass pays the single points. It skips the exact matches. For each other guess colour, look at its count. If the count is above zero, add 1 point and lower the count by one.

The picture below runs both passes on the same example. Watch the first R of the guess again in the second pass: its count is zero, because the original's R never went into `left`.

<figure data-figure="tally"></figure>

Counting how often each value appears like this is called frequency counting.

### Why the score is right

An exact match never enters the counts, and the second pass skips its position. So no position can score twice. Each 1-point match lowers a count, so each original character is used at most once. And a guess colour is refused only when every copy of it is already used.

Three shortcuts go wrong here:

- **Leaving the exact matches in the counts.** On the example above, that counts the R again and returns 5. The answer is 4.
- **Not lowering the count.** On `original = "YRBG"` and `guess = "GGRY"`, both guess Gs score from the original's single G. That returns 4, but the answer is 3.
- **Doing both jobs in one pass.** On `original = "BBYG"` and `guess = "YGRB"`, the guess asks for Y before the original's Y has been counted. That returns 1, but the answer is 3.

### Cost

The two passes do constant work at each position, so this is O(n) time. Here n is always 4. There is one count for each of the four colours, so it is O(1) space.
