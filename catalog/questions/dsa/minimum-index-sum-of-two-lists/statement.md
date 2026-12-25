You are given two lists of strings, `list1` and `list2`. A string is common when it appears in both lists. Its index sum is its position in `list1` plus its position in `list2`, with positions counted from 0.

Return every common string whose index sum is the smallest. If several tie, return all of them, in any order.

The picture shows the lists of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= list1.length, list2.length <= 1000`
- `1 <= list1[i].length, list2[i].length <= 30`
- Each string has only spaces and English letters. Capital and small letters are different.
- The strings in `list1` are all different, and so are the strings in `list2`.
- At least one string is common to both lists.
