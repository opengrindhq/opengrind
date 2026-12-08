## Split at each root and check both sides

The first number in a preorder listing is the root. Every number after it that is smaller belongs to the left side, and they come first. The numbers after that, all bigger than the root, form the right side. If the listing does not split that way, the answer is no.

Each side must itself be a valid listing, with its own root and its own bounds. So repeat the same split inside each side. Every value must also stay inside the bounds that its ancestors set.

This is correct. But on a long chain, every level scans almost the whole list, so the time is O(n^2): about 50 million steps for 10,000 numbers. Space is O(n) for the pending sides.

## One pass with a stack and a floor

Walk the list once. Keep a stack of the numbers whose right side may still be open. Keep a floor: the value every later number must be above.

When a new number is bigger than the top of the stack, the top number's left side is finished, because the new number is the start of its right side. Pop every such number, and raise the floor to the last one popped, which is the largest closed value. If a new number is below the floor, it would have to sit in a side that is already closed, so the answer is no.

On `[5, 2, 1, 3, 7, 6]`: 5, 2 and 1 go on the stack, with the floor at 0. Then 3 comes. It is bigger than 1, so 1 is popped and the floor becomes 1. It is bigger than 2, so 2 is popped and the floor becomes 2. The top is now 5, which is bigger than 3, so 3 goes on above it. Then 7 comes: it pops 3 (floor 3) and 5 (floor 5), and 7 goes on. Then 6 is above the floor of 5 and is smaller than 7, so it goes on too. Nothing was below the floor, so the answer is true.

Each number is pushed once and popped at most once, so the time is O(n) and the space is O(n).
