## Build the patterns press by press

Each press has four choices. So 1,000 presses can go 4^1000 ways, and most of those ways end in the same few patterns. We want to count the patterns, not the ways.

So keep only the patterns. Start with one pattern, all bulbs on. For each press, take every pattern we have, press each of the four buttons on it, and keep each result once.

That is safe because the next press sees only the bulbs. It can't tell how they got that way. Two routes to one pattern have the same future.

The picture below runs the third example, with 5 bulbs and 2 presses. Each step takes one pattern and presses all four buttons on it. Watch how many results turn grey: they were reached before.

<figure data-figure="every-press"></figure>

Each press starts a fresh list. The old patterns don't carry over, because we must use every press.

It never holds more than eight patterns, as we'll see below. Each press rewrites up to `n` bulbs a fixed number of times, so this takes O(n × presses) time and O(n) space. A large room with 1,000 presses means about 32 million bulbs rewritten, and nearly all of them rebuild the same eight patterns.

## Count by small cases

Why only eight? A second press of a button undoes the first, and the order of presses doesn't matter. So a pattern depends only on which buttons were pressed an odd number of times.

The picture below adds the buttons one at a time. Watch what buttons 2 and 3 do together.

<figure data-figure="wiring"></figure>

Pressing 2 and 3 is the same as pressing 1. That leaves three separate switches: buttons 2, 3 and 4. Each is flipped or not, so there are 2 × 2 × 2 = 8 patterns at most.

Three bulbs are enough to tell the eight apart. Any more bulbs just follow the same three switches. So every room with three or more bulbs has the same count.

### How many presses it takes

The number of presses still decides which of the eight we can reach. The picture below runs three bulbs for up to four presses. Each cell names buttons that make its pattern. Watch the row for button 4 alone, `011`.

<figure data-figure="growth"></figure>

The counts are 1, 4, 7 and 8, and then 8 for good. The trap is the 7. Buttons 1, 2 and 3 can each be copied by pressing the other two. Button 4 has no such pair, so two presses never do what it does alone. On `n = 3, presses = 2`, code that jumps straight to 8 is wrong.

### Rooms with one or two bulbs

With fewer than three bulbs, some of the eight patterns look the same. The picture below presses each button once in a room with two bulbs. Watch the last two buttons.

<figure data-figure="small-room"></figure>

Bulb 3 is missing, so nothing tells buttons 3 and 4 apart. One press gives 3 patterns. Two bulbs have only four patterns in all, and two or more presses reach every one.

With one bulb, any press count above zero gives 2. Button 2 leaves the bulb alone, and the others flip it.

Here is every case. The code is this table.

| Bulbs | 0 presses | 1 press | 2 presses | 3 or more |
|---|---|---|---|---|
| 1 | 1 | 2 | 2 | 2 |
| 2 | 1 | 3 | 4 | 4 |
| 3 or more | 1 | 4 | 7 | 8 |

With no presses the answer is 1, not 0. The bulbs stay on, and that is one pattern.

### Cost

A few comparisons answer any input. So this is O(1) time and O(1) space.
