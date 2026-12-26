## Transform, then sort

The numbers arrive in order, but their results may not be. With `f(x) = 2 * x * x - x + 4`, the smallest number in the first example, −3, gives 25. The next number, −1, gives only 7.

The simplest way puts the order off. Work out every result, then sort them. The picture below does this on the first example.

<figure data-figure="transform-all"></figure>

It is correct, because a sort puts any list in order. Sorting takes O(n log n) time, and the results take O(n) space.

But look at the columns just before the sort. They fall, then rise. They always have a simple shape like this, and the sort didn't use it.

## Fill the result from the ends

The input is sorted, so the results follow the curve of `f` from left to right. The sign of `a` decides the shape:

- **`a` is positive:** a valley. The results fall, then rise.
- **`a` is negative:** a hill. The results rise, then fall.
- **`a` is zero:** a straight slope, up or down, or a flat line.

`nums` may cover only one side of a valley or a hill. Then the results just rise or just fall.

### A valley

In a valley, no column between the two ends stands above both of them. So the largest result is always at one of the ends, and it belongs in the last slot of the answer.

Keep a position `left` at the first number and `right` at the last. Work out their two results, and write the higher one into the last free slot. Then move that end inward and repeat. Two positions that move toward each other like this are called two pointers.

<figure data-figure="valley"></figure>

A slope works the same way: its highest column is at an end too. So `a = 0` needs no code of its own.

### A hill

Now make `a` negative. The picture below keeps the same rule on the last example, and it goes wrong.

<figure data-figure="hill-from-back"></figure>

The last slot needs 20, but that is the top of the hill, between the ends. On a hill, the ends can't tell us the largest result.

They can tell us the smallest. No column between the ends stands below both of them. So turn the rule round: write the lower end result into the first free slot, and fill toward the back.

<figure data-figure="hill"></figure>

### Why it's correct

Take a number off either end of a valley, and what is left is still a valley or a slope. The same goes for a hill. So the rule holds at every step, and each result goes into the slot where it belongs.

When the two end results are equal, either can go first. Move only one end, though. The other result is still waiting, and a later step places it.

The loop must also run when `left` and `right` meet. That last number still needs its slot.

Compare the results, not the numbers' distances from zero. On `nums = [-3, 0, 2]` with `f(x) = x * x + 2 * x`, −3 is farther from zero than 2. But it gives 3, and 2 gives 8.

### Cost

Each step fills one slot with constant work, so the time is O(n). The answer takes O(n) space. Beyond it, only a few variables are kept, so the extra space is O(1).
