## Put a dot before each group

The groups are fixed from the right. Walk the digits from left to right. Before each digit, decide whether a dot comes first. A dot goes in front of a digit when the number of digits from that point to the end is a multiple of three, and only when a digit already sits in front of it.

On the first example, `n = 4500`, there are four digits. Here is the count for each position:

| Position | Digit | Digits from here to the end | Dot before it? |
|---|---|---|---|
| 0 | 4 | 4 | no, it is the first digit |
| 1 | 5 | 3 | yes, 3 is a multiple of three |
| 2 | 0 | 2 | no |
| 3 | 0 | 1 | no |

Writing the digits in order, with the one dot in place, gives `4.500`.

Complexity: one pass over the `d` digits, so O(d) time. The output holds the digits plus about one dot per three of them, so the text takes O(d) space. Here `d` is at most 10.

Slicing from the left is the tempting alternative. It is wrong, because a leftover group of one or two digits has to sit at the front.
