## Find the cheapest ending

Any digit can go or stay, so there are many numbers we could leave. We want one that is divisible by 25 and still has as many digits as possible.

The simplest way is to try every choice of digits to keep. With `n` digits that is 2ⁿ choices. At 100 digits it would never finish. So we first ask what a number divisible by 25 looks like.

### Only the last two digits matter

The picture below splits one number into its hundreds and its last two digits. Watch which part can make it fail.

<figure data-figure="last-two"></figure>

So a number with two or more digits is divisible by 25 when it ends in `00`, `25`, `50` or `75`. The only single digit that works is `0`. Every other choice of digits can be ignored.

### Use the latest digits

Take one ending, such as `50`. We need a `5` with a `0` somewhere after it. Everything between them must go, and so must everything after the `0`. Everything in front of the `5` can stay.

The picture below makes the same ending in two ways. Count the red digits in each row.

<figure data-figure="latest"></figure>

So search from the right. Find the latest place for the ending's last digit, and call it `tail`. Then find the latest place before it for the ending's first digit, and call it `head`.

We keep the pair and the `head` digits in front of it, so the cost is `n - 2 - head` deletions.

### Try all four

Do this for each ending and take the smallest cost. Start from the choices that need no ending: keep one `0` for `n - 1` deletions, or, with no `0`, delete all `n` digits.

The picture below runs this on the fourth example. Each step fills in one row. Its red cells are the deletions: all the digits, less the two of the pair, less those in front.

<figure data-figure="endings"></figure>

### Why nothing is missed

Whatever number is left, it is a single `0`, nothing at all, or a number with one of the four endings. We try each of these.

For one ending, the cost depends only on `head`: a later `head` means fewer deletions. Taking the latest `tail` leaves the most room to search, so no other choice gives a later `head`. This is a greedy choice: the best-looking pick each time is also the best overall.

### The single 0

It is easy to try the four endings and forget the single `0`. The picture below runs that version on `6107`.

<figure data-figure="lone-zero"></figure>

It returns 4, but deleting three digits and keeping the `0` is enough.

### Cost

Each ending needs at most two searches through the string, and there are always four endings. That is O(n) time. We store only a few positions and counts, so it is O(1) space.
