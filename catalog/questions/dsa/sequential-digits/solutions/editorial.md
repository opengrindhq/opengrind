## Check every number in the range

These numbers are rare, and nothing in the range tells us where the next one is. The simplest way is to test every number from `low` to `high`. Split it into digits, and check that each digit is one more than the one before it.

The picture below does this for the second example, one number at a time.

<figure data-figure="every-number"></figure>

It is correct, because no number is skipped. But the range can hold almost a billion numbers, and it has at most 36 answers. Nearly every test fails.

With `d` digits in a number, this takes O((high - low) × d) time. It takes O(answer + d) space: the list we return, plus the digits of one number.

## Build every candidate from its first digit and length

Look at 234. Once we know it starts at 2 and has three digits, the 3 and the 4 are forced. So the first digit and the length fix the whole number.

Another way to see it: write the digits 1 to 9 in a row. Every sequential number is a window over that row, a stretch of neighbours with no gap. The picture below picks one window, then slides it.

<figure data-figure="windows"></figure>

There are nine windows of length one, eight of length two, and so on down to one of length nine. That makes 9 + 8 + ... + 1 = 45. So build all 45 and keep the ones in the range. This is called enumerating the candidates: listing everything that could be an answer, then testing only those.

The picture below does this for `low = 60` and `high = 1500`, one length at a time. Watch where each row stops, and the order in which the list fills.

<figure data-figure="by-length"></figure>

### Why nothing is missed, and nothing needs sorting

The digits must climb by one and can't pass 9. So every number that qualifies is one of these windows, and the grid holds all of them. Zero never appears: it can't start a number, and no digit comes before it.

The order comes free. Within a row, a bigger first digit makes a bigger number. From one row to the next, a longer number is always bigger than a shorter one. So length must be the outer loop.

The picture below compares the two loop orders on the same range. With the first digit outside, 1234 goes in before 234.

<figure data-figure="loop-order"></figure>

The test `mixed-lengths` catches the swapped loops, and `high-is-sequential` catches a check that leaves out `high` itself. On `wrap-past-nine`, a loop that doesn't stop at 9 treats 10 and 11 as digits. It then returns 9011, a number that has no place in the grid.

### Cost

There are always 45 candidates of at most nine digits, however wide the range is. That is O(1) time. The only space that grows is the list we return, O(answer), and it never holds more than 36 numbers.
