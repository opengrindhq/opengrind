## Add up each prefix again

Every answer is a sum of numbers from the start of the list. The adding is easy. The hard part is to avoid adding the same numbers many times.

Start with the direct way. For each position `i`, add up every number from position 0 through `i`. The numbers from the start up to a position are called a prefix of the list.

The picture below runs this on the fourth example, `nums = [4, 2, -3, 5, 1]`. Row `i` of the grid holds the numbers in `result[i]`. Compare each row with the one above it.

<figure data-figure="every-row"></figure>

Each answer is right on its own, because its whole row is added up. But every row repeats the row above and adds one new number.

Five numbers take 15 additions. A list of 1,000 takes about half a million, and twice the length means four times the work. That is O(n²) time. The result list takes O(n) space.

## Keep a running total

Row `i` of the grid is row `i - 1` with `nums[i]` at the end. We already know what row `i - 1` adds up to: it is the last answer. So each answer is the last answer plus one number.

Keep one variable, `total`, that starts at 0. For each number, add it to `total`, then write `total` into the result.

The picture below runs this on the same list. The orange total already holds the orange cells, so they are crossed out. Only the blue cell is added.

<figure data-figure="one-total"></figure>

This is called a running total. The answers it writes are the prefix sums of the list.

### Why it's correct

Before the first number, `total` is 0, the sum of no numbers. Each step adds exactly the next number. So after `nums[i]` is added, `total` is the sum of positions 0 through `i`, which is what `result[i]` asks for.

### Ways to get it wrong

**Restarting at a negative number.** Some other list problems do set a total back to 0, so it is an easy habit to bring here. The picture below shows what it does to the same list.

<figure data-figure="restarted"></figure>

A negative number lowers the total, but the numbers before it still count.

**Writing before adding.** `result[i]` includes `nums[i]`. If you write `total` first, `nums = [9]` gives `[0]`, but the answer is `[9]`.

### Cost

Each number is read once and added once, so this is O(n) time. Beyond the result list, which takes O(n) space, only `total` is stored.
