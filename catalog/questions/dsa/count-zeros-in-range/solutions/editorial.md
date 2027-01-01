## Read every number

Counting the zeros in one number is easy. The trouble is that there can be a billion numbers.

The plain way reads them all. Take each number apart from its last digit: `rest % 10` is the digit, and `rest // 10` drops it. Add one for every 0 found.

The picture below reads the numbers up to 25. Each step runs on to the next zero. Watch how many numbers turn grey: they were read and gave nothing.

<figure data-figure="read-all"></figure>

It is correct, because no digit is skipped. But `n` numbers of up to `log n` digits make O(n log n) time, with O(1) space. For `n = 10^9` that is about nine billion digits, which is far too slow.

The zeros aren't scattered, though. The last digit is 0 at 10, 20, 30 and so on, once in every ten numbers. Anything that regular can be counted without reading it.

## Count zeros place by place

Turn the question around. Don't ask how many zeros a number has. Pick one place, such as the tens, and ask how many numbers have a 0 there. Do that for each place and add the answers. A number with two zeros is counted in two places, as it should be.

To count one place, split `n` there into three parts:

- `high`, the digits above the place;
- `cur`, the digit in the place;
- `low`, the digits below it.

The picture below counts the tens place of 205, where `high` is 2, `cur` is 0 and `low` is 5. Each row is one block: the numbers that share the same part above.

<figure data-figure="blocks"></figure>

Now write `p` for the place: 1, 10, 100 and so on. The digits below it can be filled in `p` ways, so a whole block holds `p` numbers. There are three cases:

- **Nothing above.** The 0 would be in front of the number, and nobody writes it. Count none.
- **Above is 1 to `high - 1`.** These numbers are all below `n`, so every block is whole. Count `(high - 1) × p`.
- **Above is `high` itself.** If `cur` is 0, only the lower parts 0 to `low` fit, so count `low + 1`. If `cur` is 1 or more, the whole block fits, so count `p`.

The picture below runs this on 101, with every number up to it laid out. Three steps do the work of reading 101 numbers.

<figure data-figure="by-place"></figure>

### Why nothing is missed

Every zero we write sits in one place of one number, and that number has some part above it. So each zero falls in exactly one block of one place, and each block is counted once.

Two slips come up often. Using `high × p` counts the block with nothing above, so `n = 25` gives 13 instead of 2. Using `low` in place of `low + 1` forgets the number whose lower part is all zeros. Then `n = 10` gives 0, and its only zero is lost.

### Cost

There is one step for each digit of `n`, and each step is a few divisions. That is O(log n) time: ten steps for `n = 10^9`. Only a few numbers are stored, so the space is O(1).
