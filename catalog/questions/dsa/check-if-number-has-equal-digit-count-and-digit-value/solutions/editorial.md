## Read the whole string for every position

Each digit here plays two parts. It sits at a position and makes a claim, and it is also one of the digits being counted. Mixing up the two is the easy mistake.

So take one position `i` at a time. The digit stored there, `need`, is the claim. The thing to count is the digit `i` itself. Read the whole string, count how often `i` appears, and compare that count with `need`. One difference is enough to return false.

The picture below runs this on the first example, `num = "21200"`. Watch how every row reads the same five digits.

<figure data-figure="count-again"></figure>

It is correct, because it checks each claim exactly as the question states it. But a string of n digits is read up to n times. That is O(n²) time and O(1) space. With at most 10 digits it is only 100 reads, so it is fast enough here. It still repeats work that one pass can do.

## Count every digit, then check each position

Every digit you read belongs to exactly one count. So one pass over the string can build all the counts together.

Only ten digits exist, so keep ten counts in an array called `counts`. Slot `d` holds how many times the digit `d` has been read. Reading a digit adds 1 to the slot with that number. Keeping a count for each possible value like this is called frequency counting.

The picture below reads the first example once. Watch the slots, and notice that the digit chooses the slot, not its position.

<figure data-figure="count-once"></figure>

Now the counts are final. Position `i` holds the claim about the digit `i`, and slot `i` holds its real count. The next picture puts them one above the other, so each check is a single comparison.

<figure data-figure="compare"></figure>

### Why it is correct

Each digit adds 1 to its own slot and to no other. So after the pass, slot `i` is the exact count of the digit `i`. Comparing it with position `i` is the rule itself. We return true only after every position has passed.

The checking must wait until the pass ends. A digit near the end of the string can still change the count that position 0 depends on.

### A 0 is a claim too

It is tempting to skip a position that holds 0, as if it asked for nothing. It asks for something exact: this digit must not appear. The picture below skips it on `num = "10"`.

<figure data-figure="skipped-zero"></figure>

A longer string shows how well this can hide. In `"9000000000"`, positions 0 to 8 are all right. Only the last one is wrong: it holds 0, but the digit 9 appears once.

Also keep all ten slots, even for a short string. The string `"9"` has one position, but reading it needs slot 9.

### Cost

The first pass reads n digits, and the second makes at most n comparisons. That is O(n) time. The array always has ten slots, whatever the length, so it is O(1) space.
