## Look up the field position once

The rule names one field, and every item keeps its type, color and name in the same places. So the rule key can be turned into a position once: type is 0, color is 1 and name is 2. Then each item needs only one comparison, between its entry at that position and the rule value.

Walk the list, add one for each item that matches, and return the total.

On the first example, `items = [["grape", "red", "alpha"], ["plum", "red", "beta"], ["grape", "green", "gamma"]]` with the key `color` maps to position 1. The entries there are red, red and green. Two of them equal red, so the answer is 2.

With n items there is one comparison per item, so the time is O(n). The only extra storage is the counter and the three-entry position table, so the space is O(1). The walk cannot stop early, because every matching item counts.
