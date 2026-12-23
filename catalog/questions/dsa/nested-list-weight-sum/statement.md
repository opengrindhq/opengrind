You get a nested list. Each item in it is either an integer or another list, which can hold integers and lists in the same way. In code, each item is an object that can tell you which of the two it is.

The depth of an integer is the number of lists that enclose it. An integer directly in the outer list has depth 1. An integer in a list inside the outer list has depth 2, and so on.

Multiply each integer by its depth, and return the sum of the results. An empty list adds nothing.

<figure data-figure="question"></figure>

## Constraints

- There are at most `10^4` integers in total.
- `-100 <= value <= 100` for every integer.
- Lists are nested at most `50` levels deep, counting the outer list.
