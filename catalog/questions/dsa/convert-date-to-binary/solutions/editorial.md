## Try every place, largest first

The date splits at its hyphens into three numbers, and each can be handled alone. The hard part is writing one number in base 2 with no zeros in front.

Each place in base 2 is worth twice the one to its right: 1, 2, 4, 8 and so on. The largest year is 2100, so 2048 is the largest place we need.

Read a part as a number. In code, `06` becomes 6, so its decimal zero is gone. Then go through the places from 2048 down to 1. If the place fits in what remains, write 1 and take it away. If not, write 0.

The picture below does this for the fourth example, one part of the date at a time.

<figure data-figure="try-places"></figure>

It is correct because a place that fits must be used. All the smaller places together are one short of it: 4 + 2 + 1 is 7, never 8.

There are two weak spots. The list of places must start high enough: start at 1024, and the year 2050 comes out wrong. And every small number gets zeros in front, which have to be found and cut.

## Halve, and find the last digit first

We can start from the other end, where neither problem exists.

Think of the number as dots, and put the dots in pairs. **Pairs only add twos, so what is left over must be the last digit.** It is 0 or 1, because two dots would make another pair.

The pairs hold the rest of the number. Now pair the pairs, and what is left over is the next digit. The picture below does this for the month, 6. Orange groups move on, and purple is left over.

<figure data-figure="pairing"></figure>

In code, what is left over is the remainder, `rest % 2`. The number of pairs is `rest // 2`, and it becomes the new `rest`. Stop when it reaches 0.

The picture below runs this on all three parts.

<figure data-figure="halve-parts"></figure>

### Why there are no zeros in front

Every number from 1 up is halved down to a single 1 before it reaches 0. That 1 has no partner, so it is the digit found last, and it goes first. The loop then stops, so nothing is ever written in front of it. A month and a day are never 0, so each part has at least one digit.

The digits come out last first, so turn them around. Without that, the month 6 comes out as `011`, which is 3. The zeros at the end must stay: 6 is `110`, and `11` is also 3.

### Padding to two digits

The input writes January as `01`, so it is tempting to pad the output to two digits as well. The next picture tries that on a date in January.

<figure data-figure="padded"></figure>

Two digits is the rule for the input only. In base 2, each part is as long as its number needs.

### Cost

A year has at most 12 digits here, a month 4 and a day 5. That makes at most 21 halvings, where the first approach always tries 36 places. Both are O(1) time and O(1) space, because a date never gets longer. For any number n, halving takes O(log n) steps, one for each digit.

Most languages can do the conversion for you. Python's `bin(6)` gives `0b110`, so cut the first two characters. In an interview, ask whether you may use it, and know the loop behind it.
