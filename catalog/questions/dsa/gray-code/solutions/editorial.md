## Copy the list backwards

Listing every number once is easy. The hard part is the order: each step may change only one bit, and the last number must lead back to the first.

The obvious order is to count up. The picture below checks it for `n = 3`. Watch how many digits change at each step.

<figure data-figure="count-up"></figure>

Counting up from 1 to 2 turns `01` into `10`, which changes two bits. From 3 to 4 all three bits change.

Look at that step from 3 to 4 again. The rows for 4 to 7 are the rows for 0 to 3 in the same order, with a 1 in front. The first half ends at `11`, but its copy starts over at `00`. That jump is what breaks the rule.

So don't start the copy over. Start it from where the first half ended, and walk back. The two rows at the join are then the same number, except for the new bit.

That gives a way to build the list. Start with `[0]`. For each new bit, copy the list so far, last number first, and set the new bit in every copy. The picture below runs it for `n = 3`. The blue row is copied to the end, and the purple digit is the new bit.

<figure data-figure="backwards"></figure>

The result is called the reflected Gray code, because the second half mirrors the first.

### Why every step changes one bit

There are four places to check, and each one holds:

- **Inside the old half,** nothing changed, so it still follows the rule.
- **Inside the copies,** neighbours were neighbours before. Both got the same new bit, so they still differ in one.
- **At the join,** a number meets its own copy. Only the new bit differs.
- **From the last number to the first,** the last copy is of 0, so it is the new bit alone. That is one bit from 0.

No number repeats, because the old numbers lack the new bit and the copies have it.

The trap is copying in the original order. That builds plain counting again. The test `five-bits` catches it.

### Cost

The list doubles for each bit, so the copies made are 1 + 2 + 4 and so on, which adds up to `2^n - 1`. Each takes constant work, so this is O(2^n) time. The list itself takes O(2^n) space. No answer can be faster, since `2^n` numbers must be returned.

## Shift and XOR

The same list has a direct formula. The number at position `i` is `i ^ (i >> 1)`, so no earlier part of the list is needed.

Shifting `i` right moves each digit one place over, so it lines up with the digit to its right. XOR gives a 1 where two digits differ. So each digit of the result says whether a digit of `i` differs from its left neighbour. The first digit is compared with a zero.

The picture below fills the list for `n = 3`. Blue marks the digits that counting up just flipped. Purple marks the one digit of the result that changed.

<figure data-figure="formula"></figure>

### Why only one digit changes

Counting up by one flips a run of digits at the right end. The ones there turn to zeros, and the zero before them turns to a one.

Inside that run, both digits of a pair flip, so they compare the same as before. The run's leftmost digit is the only one whose left neighbour stayed put. So exactly one comparison changes, and one digit of the result with it.

The last `i` is all ones. Only its first digit differs from its left neighbour, so the last result is the top bit alone, one bit from 0.

No number repeats either. From the left, each digit of `i` can be worked out from the result, so two positions can't give the same number.

The trap is shifting left. For `n` of 2 or more, the list then goes from 0 straight to 3, two bits at once. The test `six-bits` catches it.

### Cost

Each number takes one shift and one XOR, so this is O(2^n) time. The answer takes O(2^n) space, and the work beside it is O(1).
