## Search for each code in turn

One missing code makes the answer false, and any of them could be the missing one. With `k = 20` there are about a million codes to check.

The simplest way is to do just that. Build each code, zeros in front included, and search `s` for it. If a search fails, the answer is false. If none does, it is true.

The picture below runs this on `s = "0000011111"` with `k = 2`. Each row of the grid is one code, and each cell is a block of two characters.

<figure data-figure="search-each"></figure>

This is correct, because it checks exactly what the question asks. But look down any column: the same block is read again for code after code. Up to 2^k searches can each read `n` blocks of `k` characters. That is O(2^k · n · k) time in the worst case, and O(k) space for the code.

## Collect every window as text

Turn the question around. A code can only appear in `s` as one of its blocks of `k` characters. So read the blocks once, and see which codes come up.

A block that slides along the string like this is called a window, and here its size is fixed. Put each window in a set, which keeps one copy of each different text. If the set ends with 2^k texts, every code came up.

The picture below reads the same string. Watch which code never turns green.

<figure data-figure="collect"></figure>

Nine windows are more than four codes, yet `10` is missing. Having enough windows is not enough, because windows repeat. Count the different ones.

There are at most `n` windows, and each is copied as `k` characters. So the time is O(n · k). The set holds at most min(n, 2^k) texts of length `k`, so the space is O(min(n, 2^k) · k).

## Rolling bitmask of the last k bits

Copying each window reads almost the same characters again. Two neighbouring windows share all but one character at each end.

So don't copy the window. Read it as a number in binary, and get the next number from the last one:

1. Shift left, which doubles the number, and add the new bit on the right.
2. Clear the bit that left the window. A mask of `k` ones, `2^k - 1`, keeps the lowest `k` bits and drops the rest.

The picture below does this on `s = "01101001"` with `k = 2`. Watch the top row of bits: when a 1 leaves the window, it is the third bit from the right, and the mask clears it. The last character is never read, because every code has been found by then.

<figure data-figure="slide"></figure>

Each step reads one new character, whatever `k` is. The number also says where to look. The codes of length `k` are exactly the numbers from 0 to `2^k - 1`, so an array with one slot per code can remember what was found. This is called a rolling bitmask.

The next picture runs the same steps with the slots. Count a code only when its slot was empty. Once the count reaches 2^k, the answer is true.

<figure data-figure="mark-off"></figure>

### Why nothing is missed

Every window ends at some character, and the loop looks at the window ending there. Two different codes of the same length are different numbers, so they never share a slot. Counting only empty slots makes the count the number of different codes found.

Two details matter:

- **Wait for a full window.** The first `k - 1` numbers come from fewer than `k` characters. On `"01110"` with `k = 2`, counting the first `0` as code `00` gives true, but `00` is missing.
- **Include the last window.** On `s = "01"` with `k = 1`, the last window holds the only `1`. A loop that stops one step early returns false.

### Cost

If `s` has fewer windows than there are codes, the answer is false before any array is made. This also covers a `k` larger than the string. It covers `k = 20` too: a million codes can't fit in half a million windows.

Otherwise each character takes constant work and the array has 2^k slots, no more than `n`. So the time is O(n) and the space is O(2^k).
