Two lists of strings are given. A string is common when it appears in both lists. Each string has a position in each list where it appears, counting from 0. The index sum of a common string is its position in the first list plus its position in the second.

Return every common string whose index sum is as small as possible. The answer may come back in any order.

## Constraints

- `1 <= list1.length, list2.length <= 1000`
- `1 <= list1[i].length, list2[i].length <= 30`
- Each string has only spaces and English letters.
- The strings in `list1` are all different, and so are the strings in `list2`.
- At least one string is common to both lists.
