## Compare every pair

Two matching dominoes can look different, because one of them may be turned around. They can also sit anywhere in the list.

The simplest way is to check them all. Take each position in turn, and compare its domino with the one at every later position. Compare the two as written, then with one of them turned. Either match counts as one pair. Looking only at later positions means no pair is counted twice.

The picture below runs this on `[[2, 5], [5, 2], [5, 5], [2, 5], [5, 5]]`. The grid has a cell for every pair: the row is the earlier position, the column the later one. A match turns the cell green, and anything else crosses it out.

<figure data-figure="compare-all"></figure>

It is correct, because no pair is skipped. But one comparison settles only one cell. For 40,000 dominoes that is about 800 million comparisons. This is O(n²) time and O(1) space, which is too slow.

## Count each form

Turning a domino never changes which two numbers it holds. So write every domino with its smaller number first. Both `[5, 2]` and `[2, 5]` become 2, 5. Now matching dominoes look exactly the same, and there is no turning left to think about.

That lets us count instead of compare. A new domino makes one pair with every earlier domino of the same form. We don't need to know where those are, only how many there are.

Walk the list once, keeping a count for each form. For each domino:

1. Write it smaller number first.
2. Read how many earlier dominoes had that form, and add that to the total.
3. Raise the count for that form by one.

The picture below runs this on the same list. Watch the grid: one look now settles a whole column. The numbers in the bottom line under the dominoes, 0, 1, 0, 2 and 1, add up to the answer, 4.

<figure data-figure="count-forms"></figure>

Finding a count by its form like this uses a hash map, a store that finds a value by its key. The form is the key and the count is the value. Here the numbers stop at 9, so a plain array works too: 2, 5 becomes slot 25.

### Why nothing is missed

Every pair has an earlier domino and a later one. When the walk reaches the later one, the earlier one is already counted under the same form. So each pair is added exactly once, by its later domino.

Skipping the first step breaks it. If the key is the domino as written, `[2, 1]` and `[1, 2]` get separate counts. On `[[2, 1], [1, 2], [3, 4]]` that mistake returns 0, but the answer is 1.

The order of steps 2 and 3 matters too. Raise the count first, and every domino pairs with itself. On `[[7, 2]]` that returns 1, but one domino makes no pair.

### Cost

Each domino needs a fixed amount of work: put two numbers in order, read a count and write it back. That is O(n) time. Numbers from 1 to 9 make only 45 different forms, so the counts never outgrow a fixed size, however long the list is. That is O(1) space.
