A nested list holds integers and other nested lists, to any depth. The depth of a number is how many lists enclose it. A number sitting directly in the outer list has depth 1, a number one list further in has depth 2, and so on.

Return the sum of every integer multiplied by its depth.

## Constraints

- Each element of `nested_list` is an integer or a nested list.
- The whole structure holds at most `10^4` integers in total.
- No list is nested more than `50` levels deep.
- `-100 <= value <= 100` for every integer.
