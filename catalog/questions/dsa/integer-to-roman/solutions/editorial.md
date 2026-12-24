## Take the largest value that fits, pairs included

Most of a Roman numeral is easy: write the big symbols first, then the smaller ones. The 4s and 9s are the hard part, because there a smaller symbol comes first.

### The walk that breaks on a 4

Leave the pairs out for now. List the seven symbols from M down to I. Take the largest value that fits, write its symbol, take the value away, and go again.

The picture below runs this on 246. Watch the symbols written when the tens are reached.

<figure data-figure="seven-only"></figure>

It writes four X's for the 40, and no symbol may stand four times in a row. The sum is right, but the numeral is not. The list has nothing worth 40.

### Where the pairs belong

Each decimal place is written on its own. The picture below shows every digit in every place, then marks the ones that hold a pair.

<figure data-figure="nine-digits"></figure>

Only 4 and 9 hold one. So stop thinking of XL as an X taken away from an L. Think of it as one more symbol, worth 40.

### The same walk, thirteen entries

Add the six pairs to the list, each at its own value. The loop doesn't change at all. The picture below runs it on 246 again. Watch the 40 this time.

<figure data-figure="with-pairs"></figure>

The first walk wrote eight symbols and broke the rule. This one writes six, in five takes, and is right. Always taking the largest piece that fits, and never going back, is called a greedy algorithm.

### Why it's always right

An entry can fit only while what is left is below the entry above it, or it would have taken that one instead.

- **X repeats at most three times.** Four X's make 40, and XL would have taken those first. I and C are stopped in the same way by IV and CD. M stops at three because the number is at most 3999.
- **V, L, D and the pairs appear at most once.** Two V's make 10, which X takes first. After a pair, too little is left for the same pair again: after IX, 0; after XC or XL, less than 10; after CM or CD, less than 100.

So each place comes out as one of the nine patterns in the grid. The places come out in order too, because the values only go down.

One near-miss is to add more pairs, such as IL for 49. The I belongs to the ones and the L to the tens, so that pair crosses two places. The test `forty-nine` expects XLIX: XL for the 40, then IX for the 9.

### Cost

The list always has 13 entries. The longest numeral, for 3888, has 15 symbols. So the work never goes past a small fixed amount, whatever the number: O(1) time and O(1) space.
