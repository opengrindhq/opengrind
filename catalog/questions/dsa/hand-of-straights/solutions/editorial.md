## Sweep the values from smallest up

Each group holds consecutive numbers, so the smallest number left in the hand has only one possible role: it must be the first card of a group. Every card of that number that is still left has to start a group too. Nothing else can use those cards.

So count the cards of each number, then walk the numbers from smallest to largest. At a number with cards left, start that many groups. Each new group takes one card of each of the next `group_size - 1` numbers. If any of those numbers has too few cards left, the answer is no. Otherwise, carry on. The choice is forced at every step, so the sweep never has to go back.

Before any of this, check that the hand length is a multiple of the group size. If it isn't, no split is possible.

Take the first example, `hand = [10, 11, 12, 11, 12, 13]` with groups of 3. The counts are 10 once, 11 twice, 12 twice and 13 once. At 10 one group starts, taking 10, 11 and 12. That leaves 11 once, 12 once and 13 once. At 11 one group starts, taking 11, 12 and 13, which leaves nothing. The answer is true.

Cost: sorting the distinct numbers takes O(n log n) time, and the counts take O(n) space. Each card is taken once, so the sweep itself is linear.
