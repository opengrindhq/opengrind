## Tax one dollar at a time

One income can pay several rates. The first dollars pay the lowest bracket's rate, and later dollars pay other rates. So there is no single percent to multiply by.

The simplest way is to ask about each dollar alone. Look through the brackets from the lowest. The first one whose upper edge reaches the dollar is the one that taxes it. A dollar taxed at 20 percent owes 20 cents, so we add up cents and divide by 100 at the end.

The picture below runs this on the fourth example, with 7 dollars of income. Watch the crosses: each one is a bracket we looked at for nothing.

<figure data-figure="one-dollar"></figure>

This is correct, because every dollar finds its own rate. But dollars 3, 4 and 5 all do the same search and get the same 20 percent. With `n` brackets, the time is O(income × n), which is 100,000 lookups at most here. It would be far too slow for an income in the billions. The space is O(1).

## Tax each bracket's slice

All the dollars inside one bracket pay the same rate. So we don't need to visit them. We only need to count them, and one subtraction does that.

Walk the brackets from the lowest, and remember `edge`, where the bracket before this one ended. The dollars inside this bracket start just after `edge`. They end at `upper`, or at the income if that comes first. So their number is `min(income, upper) - edge`.

Multiply that count by the percent, divide by 100, and add it to the tax. Then `upper` becomes the new `edge`.

The picture below runs this on the same income. The same seven cells turn green, but now a whole bracket fills in one step. Watch bracket 2: it could hold three dollars, but the income ends after two of them.

<figure data-figure="one-bracket"></figure>

### Why it is correct

Each bracket starts exactly where the last one ended. So no dollar is counted twice, and none is missed up to the income. Once `edge` has reached the income, every dollar is taxed and the walk can stop.

That stop matters. In the fourth example, the last bracket starts after 8 dollars, but the income is 7. Without the stop, its count would be 7 − 8 = −1, and the tax would come out as 1 and not 1.8.

Two other mistakes are common. Taxing the whole income at the last rate it reaches gives 1.6 on `brackets = [[3, 0], [8, 20]]` with an income of 8. The answer is 1, because the first 3 dollars are free. Skipping the bracket the income ends in loses its dollars. On `brackets = [[9, 30]]` with an income of 4, that returns 0, but the answer is 1.2.

### Cost

Each bracket takes a few sums, however many dollars it holds. With `n` brackets, that is O(n) time. Only the edge and the tax so far are kept, so the space is O(1).
