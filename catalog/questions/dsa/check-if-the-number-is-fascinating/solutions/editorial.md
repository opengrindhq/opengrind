## Count each digit in turn

The joining is easy. The hard part is being sure the nine digits are the right nine, with none missing, repeated or 0.

The simplest way is to check the rule word for word. Write `n`, `2 * n` and `3 * n` as text and join them. If the result doesn't have nine characters, return `false`. Then take each digit from 1 to 9 and count how often it appears. Every count must be 1.

The picture below counts the digits of the first example. Watch the top row: each step reads all of it to learn about one digit.

<figure data-figure="count-each"></figure>

Nothing here checks for 0, and nothing has to. The nine places are filled by the nine digits we counted, so there is no place left for a 0.

This is correct. It reads the same nine characters up to nine times, which is 81 reads. The numbers are so small that it costs nothing you could notice. Still, one reading is enough.

## Join the three numbers and check the digits

Picture nine boxes, one for each digit from 1 to 9. Walk the joined number once and let each digit take its own box.

Two things can go wrong. A digit's box may already be taken, or the digit may be 0, which has no box. If neither happens, nine digits took nine different boxes. There are only nine boxes, so none is empty.

The boxes are a set: a collection that holds each value once and can quickly tell you whether a value is in it. In the code it is called `seen`.

<figure data-figure="fill-boxes"></figure>

The next picture walks 182, which joins to 182364546. Watch what happens at the second 4.

<figure data-figure="box-taken"></figure>

### The length comes first

The box argument needs exactly nine digits, so the code checks the length before the walk. The picture below works out the joined number for 457.

<figure data-figure="too-long"></figure>

Every `n` up to 333 joins to nine digits, because `3 * n` is at most 999. Every larger `n` gives ten or eleven.

### The 0 that is easy to miss

It is tempting to check only that all nine digits are different. That fails for 267, which joins to 267534801. No digit repeats, but a 0 sits where the 9 should be.

<figure data-figure="no-box"></figure>

Of all the three-digit numbers, 267 is the only one that catches this mistake. Few people would find it by trying examples, so reason about the 0 instead.

### Cost

The joined number has at most eleven digits, whatever `n` is. The walk reads at most nine of them, and the set holds at most nine. So this is O(1) time and O(1) space.
