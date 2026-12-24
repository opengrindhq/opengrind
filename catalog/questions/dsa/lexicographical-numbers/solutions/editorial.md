## Sort the digit strings

The order isn't numeric: 10 comes before 2, because `"1"` comes before `"2"`. The first digit decides, then the second, as letters do in a dictionary.

The simplest way is to do exactly that. Turn each number into text, sort the texts, and turn them back. It is correct, because comparing text is the order we were asked for.

For `n` numbers the sort takes about n log n comparisons, so it is O(n log n) time. The texts take O(n) space. The question asks for O(n) time and O(1) extra space. The sort works to find an order that the digits already give us.

## Depth-first walk of the digits

Group the numbers by how they begin. Everything that begins with 1 comes before everything that begins with 2. Inside the first group, 1 itself comes first, then 10 and all that begins with 10, then 11, and so on.

So the numbers form a tree. From each number, lines lead to the numbers made by adding one digit to its end. List a box, then every box its lines lead to, then the next box. That walk is a **depth-first search**, and the order it visits boxes in is the answer.

The picture below walks the tree for `n = 12`, drawn sideways. Watch it finish the numbers that begin with 1 before it reaches 2.

<figure data-figure="digit-walk"></figure>

Each number has one box, reached from the number without its last digit. So nothing is missed or repeated. When one child is over `n`, the ones after it are bigger still, so we can stop there.

The walk visits each number once: O(n) time. But each call waits for the calls it made. They go as deep as `n` has digits, so the space is O(log n). That is only five calls at most here, but it isn't O(1).

## Step from each number to the next

The calls remember one thing: the way back. But the number holds that already. Drop the last digit of 12 and you are back at 1. So the current number alone tells us the next one:

- **Go longer.** If the number times ten is at most `n`, that is the next number.
- **Step to the next box.** Otherwise, add one.
- **Go back first** when adding one can't work: the number ends in 9, or it is `n` itself. Drop digits until neither is true, then add one.

The picture below takes the same tree one step at a time. Watch the sum that finds each next box.

<figure data-figure="next-number"></figure>

With `n = 12` only one step goes back. The next picture uses `n = 25`, and shows just the places where a digit is dropped.

<figure data-figure="back-up"></figure>

One drop is not always enough. With `n = 999`, the number 199 ends in 9, and so does 19. Drop both to reach 1, then add one: 2 comes next. That is why the code uses a `while` loop. An `if` would go from 199 to 20, and skip 2.

### Why it is right

Going longer gives the smallest longer number that begins with this one. When nothing longer fits, the next in line is the number one more, if it begins the same way. If it doesn't, or it is over `n`, this whole group is finished. So we drop a digit and ask the same question there. These are the depth-first walk's own moves, without the calls.

Going back must end with adding one. Dropping a digit only returns to a number that is already listed. On `n = 12`, a version that stops there goes from 12 back to 1, and round again.

### Cost

Most steps are one sum. A step that goes back may drop several digits, but each dropped digit was added by an earlier step. The one exception is the drop after the last number. So there are at most `n` drops in all, and the time is O(n). We keep only the current number, so the extra space is O(1).
