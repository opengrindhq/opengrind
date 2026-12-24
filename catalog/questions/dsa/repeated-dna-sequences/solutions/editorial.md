## Compare every pair of windows

A piece can start at almost any position, and it can overlap its own copy. So we can't cut the string into blocks of ten and compare those.

Take every ten letters in a row instead. Each such stretch is called a window. A string of `n` letters has `n - 9` of them, one for each start. Compare each window with every later one. When two match in all ten letters, list that piece, unless it is listed already.

The picture below does this for `CTCTCTCTCTCTCT`. Each step compares one pair and settles one cell of the grid.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 100,000 letters make about 5 billion pairs. That is O(n²) comparisons, which is too slow. The windows themselves take O(n) space.

Look at what is wasted. Each window is read again for every partner it meets. If we could remember the pieces already passed, one question would do: have I seen this one before?

## Slide a twenty-bit code along the string

There are only four letters, so two bits can name each one: A is 0, C is 1, G is 2 and T is 3. Ten letters then fit in twenty bits, which is one small number. Two windows read the same exactly when their numbers are equal.

We don't have to build each number from nothing. Two neighbouring windows share nine letters. Watch the blue digits in the picture below. They were in the last number too, one digit further right, and nothing reads them again.

<figure data-figure="slide"></figure>

In code, that is `((code << 2) | bits) & mask`. The shift makes room, the `|` adds the new letter, and the mask keeps the low twenty bits. This is a rolling code: each window's number comes from the last one in a single step.

Now walk the string once and keep a table of the numbers seen, a hash set. From the tenth letter on, look up each window's number before adding it. If it is there, this piece has come before, so list it unless it is listed already.

In the picture below, watch for the first number that comes back.

<figure data-figure="codes-seen"></figure>

The brute force made ten comparisons here. Five lookups give the same answer.

### Why nothing is missed

Take any piece that repeats. When its second copy is read, the first copy's number is already in the table, so the lookup finds it. No false match is possible either, because different letters give different bits.

Two small mistakes break this:

- **No mask.** The number then holds every letter so far, not the last ten. On `ACGTACGTACGTACG` no number ever comes back, and the answer is empty.
- **Looking up before ten letters are read.** On `AAAAAAAAAAA` the number is 0 after one letter and 0 after two. The code then reports a repeat after two letters.

### Cost

Each letter costs one update and one lookup, so this is O(n) time. The table holds at most one number per window, so it is O(n) space.

A set of the ten-letter strings themselves is also O(n), since ten is fixed. The numbers take less memory, and a slide no longer copies ten letters.
