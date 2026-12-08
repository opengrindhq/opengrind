## Scan the whole list

Walk the list once and note every position that holds the target. The first note and the last note are the answer. The scan is O(n) time and O(1) extra space, and it always gives the right answer. It does not meet the requirement, though. The statement asks for O(log n) time, and a list of 100,000 values takes 100,000 looks even when the target sits at one end.

## Two searches for the edges

The list is sorted, so every copy of the target sits side by side. The copies form one block, and the answer is the two edges of that block. Each edge can be found with a halving search.

First, find the first position whose value is at least the target. If the value there is not the target, the answer is -1 and -1. Otherwise, find the first position whose value is greater than the target, and step back one. That position is the last copy.

Each halving search takes O(log n) steps, so the whole solution is O(log n) time and O(1) extra space.

Take `[2, 4, 4, 4, 9, 11, 11]` with target 4. The first value at least 4 is at position 1, and that value is 4, so the start is 1. The first value greater than 4 is at position 4, the 9. Step back one, and the end is 3. The answer is `[1, 3]`.
