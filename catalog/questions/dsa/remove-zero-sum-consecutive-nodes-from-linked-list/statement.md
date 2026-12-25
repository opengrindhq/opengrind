You are given the head of a singly linked list of integers.

A run is one or more nodes next to each other. Find a run whose values add up to zero and delete all of it. Repeat until no such run is left. A single node holding 0 is such a run.

Return the head of the list that remains, or an empty list if every node is deleted. Different deletion orders can leave different lists. Any list that can be left at the end is accepted.

The picture shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of nodes <= 1000`
- `-1000 <= node value <= 1000`
