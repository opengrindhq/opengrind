## Try every pair of digits

The answer must use a digit from each list, but we don't know which two. They might even be the same digit.

So try every choice: one digit from `nums1` with one from `nums2`. Two cases come up:

- The digits are equal. One copy serves both lists, so the number is that single digit.
- They are different. The number needs both, and it is smallest with the smaller digit in front.

The picture below runs this on `nums1 = [2, 6, 4]` and `nums2 = [6, 9]`. Each step writes one cell of the grid, and the box beside it keeps the smallest number so far. Watch what happens when 6 meets 6.

<figure data-figure="every-pair"></figure>

It is correct, because the answer uses some digit from each list, and every such choice is tried. Any extra digit would only make the number longer.

The cost is O(n1 × n2) time and O(1) space. With at most 9 digits in each list, that is 81 pairs at most, so it is fast enough here. But most of the grid is wasted work, and the picture shows two ways to skip it.

## Shared digit first, otherwise the smallest pair

In that grid, 6 beat every other cell because it has one digit. Every one-digit number is smaller than every two-digit number. So ask first: can one digit do the whole job?

It can only if both lists have it. Put each list in a set, so that "is this digit here?" takes one lookup. Then try the digits from 1 up to 9.

The picture below does this on the same two lists. Each digit has a column, coloured where a list has it. Watch for the first column coloured in both rows.

<figure data-figure="shared-digit"></figure>

Going from the smallest digit up means the first match is the smallest one.

Often there is no match. Then the number needs two digits, one from each list. A larger digit in either place only makes the number larger, so each list gives its smallest. The smaller of the two goes in front, because the first digit counts tens.

The picture below shows this on the first example, `nums1 = [8, 6]` and `nums2 = [2, 9, 4]`. The nine digits have been tried and none is in both lists. Watch the larger digits fade, then the number fill in.

<figure data-figure="smallest-two"></figure>

### Why nothing is missed

Every number is either one digit long or longer. The walk from 1 to 9 tries all the one-digit numbers in order. Only when all of them fail do we build a longer one, and then two digits are enough.

The order of the two checks matters. On `nums1 = [2, 6, 4]` and `nums2 = [6, 9]`, going straight to the smallest digits builds 26. The answer is 6.

### Cost

Building the sets and finding the smallest digits reads each list a fixed number of times. The walk tries at most nine digits. So this is O(n1 + n2) time. Each set holds at most nine digits, so it is O(1) space.
