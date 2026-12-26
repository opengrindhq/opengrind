## Add up afresh for each longest side

We want as many sides as we can get, but one giant side can stop the shape from closing. Trying every choice of sides doubles the work with each new side, so 100,000 sides are hopeless.

Instead, pick one side to be the longest. Which others should join it? Take `nums = [100, 4, 1, 300, 3, 5, 2]`. The picture below uses its five shortest sides, with 5 as the longest.

<figure data-figure="partners"></figure>

Each side that joins makes the others reach further, and it makes the perimeter larger. The longest side doesn't change. So the best choice is every side that isn't longer, equal ones included.

Sorting puts those sides just before it. When sides are equal, the last of them has all the others before it. For each side, add up everything before it. If that sum is strictly more than the side, they close, and the sum plus the side is the perimeter.

The picture below does this for all seven sides, sorted. Watch the blue cells: they are the numbers we add.

<figure data-figure="add-afresh"></figure>

It is correct, but each row adds the same numbers as the row above, plus one more. For `n` sides that is about n²/2 additions, which is five billion for 100,000 sides. The time is O(n²). The Python code also copies the sides before each one, which takes O(n) space.

## Carry the sum forward

The sum for the next side is the sum we just had, plus the side we just tested. So keep one **running sum** and add to it once per step.

The picture below runs this on the same sides. Watch the comparison at each step, between the purple side and the blue sum just before it.

<figure data-figure="carry"></figure>

This is a greedy method: for each longest side it always takes everything it can. The running sum is also called a prefix sum.

### Why nothing is missed

Every polygon has a longest side, and we test every side in that role. We test it with all the sides before it, so if they can't reach past it, no smaller choice can.

The last side that closes gives the answer. Its perimeter includes every side before it, so it is larger than any earlier one. That is why `best` is simply replaced.

We never check for three sides. In sorted order, a single side before can't be longer than the one we test. So a sum that is strictly more has at least two sides in it.

### Traps

**Only trying the three longest.** For `[1, 1, 1, 1, 3]` the three longest are 1, 1 and 3, which don't close. All five together do, and the answer is 7.

**Accepting a match.** With `>=` in place of `>`, `[2, 3, 5]` returns 10. The shape is flat, so the answer is -1.

**Giving up when the longest side fails.** In the picture, 300 and 100 both fail, but the five sides before them still make 15.

**Stopping once a side fails.** For `[1, 1, 10, 12, 13]`, 10 fails and 12 is only matched. But the sides before 13 add up to 24, so all five close, and the answer is 37.

**A 32-bit sum.** The perimeter can reach 10¹⁴, so C++ and Java need a 64-bit integer.

### Cost

Sorting takes O(n log n) time. The walk does one addition and one comparison for each side, so the sort decides the total. We keep two numbers, so it is O(1) space beyond what the sort uses.
