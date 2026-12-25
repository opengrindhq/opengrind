## Add up every odd-length window

One number can sit in many subarrays, so it goes into the total many times. The plain way is to visit every subarray and see.

Such a run of neighbours is also called a window. Try every start and every end. The length is `end - start + 1`. When it is odd, add up the numbers from start to end, and put that sum in the total.

The picture below runs this on the second example. The grid has one cell for every subarray, its row the start and its column the end. Watch how odd and even take turns along each row.

<figure data-figure="every-window"></figure>

It is correct, because no subarray is skipped. The slow part is the adding. `[6, 1, 8]` is added from scratch, although 6 was already read on its own.

There are about n²/2 windows, and each sum takes up to n additions. So the time is O(n³). Only a few variables are kept, so the space is O(1). For 100 numbers that is 85,850 additions, which still runs in time. Keeping a running sum as the end moves would bring it to O(n²).

## Count the odd windows each position is in

Turn the question round. Don't ask what each subarray adds up to. Ask how many odd-length subarrays hold each number, because the number goes into the total exactly that many times.

A subarray that holds position `i` starts at `i` or before it, and ends at `i` or after it. That gives `i + 1` starts and `n - i` ends. Any start goes with any end, so we multiply them.

How many of those are odd? The picture below answers it for the 20 in the fourth example. Watch the last stage, where the cells pair up.

<figure data-figure="one-number"></figure>

So the count is `(starts × ends + 1) / 2`, rounded down to an integer. That is the same as half of the product, rounded up. Multiply the number by its count to get its share, and add up the shares.

The picture below does this for every number in the list. Each step tints the block of subarrays that hold the current number. The green cells are the odd ones, and their number is the count.

<figure data-figure="walk"></figure>

This is called contribution counting: each item adds its own share to the total, and no subarray is ever added up.

### Why it is right

Moving the start or the end by one place changes the length by one, so neighbours in the block are one odd and one even. There are two cases:

- **There is an even number of starts, or of ends.** The whole block splits into such pairs, so exactly half is odd.
- **Both counts are odd.** The block pairs up except for one cell. That cell can be the number alone, which has length one. So the odd subarrays win by one.

Rounding half up covers both cases.

### Two traps

- **Rounding the count down.** This loses the leftover subarray. On `[9]` the count becomes 0, so the answer is 0 instead of 9.
- **Stopping at length three.** Every odd length counts. On the fourth example that gives 176, but the answer is 237. The missing 61 is the whole list, of length five.

### Cost

Each number costs a few additions and multiplications, so the time is O(n). We keep a handful of variables, so the space is O(1).
