## Turn letter by letter

Each turn is small, but where it takes you depends on where you face now. A right turn from `N` gives `E`. The same right turn from `W` gives `N`.

So keep the heading you face and follow the string. There are four headings and two kinds of turn, which makes eight cases. Two small lookups hold them: one says what is to the right of each heading, the other what is to the left.

The picture below runs this on `LLRLL`, the fourth example. Watch the tinted entry: it is the only one that step needs.

<figure data-figure="turn-by-turn"></figure>

It is correct because it does what the question says, one letter at a time. It reads each letter once, so it takes O(n) time. The lookups always hold eight entries, so the space is O(1).

That is already fast enough. What's weak is the eight entries typed by hand: one wrong entry gives wrong answers. It also hides something simpler about the turns.

## Count the net turns

An `R` and an `L` cancel, wherever they stand in the string. So the order of the turns doesn't matter. Only how many more there are of one than of the other does.

Keep one total. Add 1 for each `R` and take 1 away for each `L`. A total of 2 means two turns to the right overall. A total of -3 means three to the left.

The picture below walks the same example. The numbers stand four to a row, so the column a total stands in is its heading. Watch the compass and the total move together.

<figure data-figure="net-total"></figure>

The total ends at -3, in the same column as 1. Three left turns and one right turn both end on `E`.

### When the total passes a full circle

Four turns the same way bring the pointer back to where it was. So adding or taking away 4 never changes the heading. The picture below runs the third example, seven right turns, and shows the total reach a second row.

<figure data-figure="full-circle"></figure>

So every total can be brought into 0 to 3 by adding or taking away fours. That is the remainder after dividing by 4, and wrapping numbers round like this is called modular arithmetic. The result is a position in `NESW`.

### The trap below zero

In Python, `-3 % 4` is 1, which is what we want. In C++, Java and JavaScript it is -3, because `%` keeps the sign. That is not a position in the string.

Adding 4 and taking the remainder once more fixes it: `((net % 4) + 4) % 4`. A single `L` is enough to catch the mistake. Its total is -1, and the answer is `W`.

Dropping the sign is not a fix. It turns -1 into 1, and gives `E` for that same single `L`.

### Cost

Each letter changes the total once, and the last step is one sum. That is O(n) time. Only the total is kept, so it is O(1) space.
