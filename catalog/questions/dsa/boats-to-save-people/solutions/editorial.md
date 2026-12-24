## Scan for the best partner

Two people in a boat is the most we can hope for, so every free seat matters. The hard part is choosing who shares with whom.

Start with the heaviest person, who is the hardest to place. They need a boat whatever we do. Look through the others, from heavy to light, for the first one who fits with them. If someone does, the two leave together. If nobody does, the heaviest rides alone. Then do the same for the people left.

The picture below runs this on the fourth example, six people with a limit of 10. Watch how many people each step looks at.

<figure data-figure="scan"></figure>

It gives the right answer. But each boat can cost a walk over everyone still waiting. With 50,000 people who are all too heavy to share, that is over a billion looks. The time is O(n²), and the list of people waiting takes O(n) space.

## Lightest and heaviest together

The scan does more than it needs to. We only have to look at one person: **the lightest**. If the lightest doesn't fit with the heaviest, nobody does.

If the lightest does fit, is it right to put them together? Take any plan where the heaviest shares with someone else. The picture below swaps the partners in such a plan.

<figure data-figure="swap"></figure>

Boat A gets a lighter partner, so it still fits. The 3 moves to boat B, beside someone no heavier than the 7. It fitted with the 7, so it fits there too. If the heaviest had been alone, the lightest could simply move in. No plan needs an extra boat after the change.

So sort the weights and keep one marker on the lightest person waiting and one on the heaviest. Each step fills one boat. The heaviest always leaves, and the lightest leaves too if the pair fits. Two markers moving toward each other like this is called two pointers, and taking the safe choice each time is called greedy.

The picture below shows the run. Each cell of the grid is a possible boat, and the diagonal is for riding alone. Watch how much of the grid is crossed out without a single sum.

<figure data-figure="close-in"></figure>

### Why nothing is missed

Every step settles the heaviest person in one of two safe ways. If the pair is too heavy, riding alone was forced. If it fits, the swap shows that sharing costs nothing. The people left are the same problem, only smaller.

Three details break a near miss:

- Pairing neighbours in weight order wastes the light people on each other. With weights 1, 4, 1, 4 and a limit of 5, it uses 3 boats where 2 are enough.
- A pair that weighs exactly the limit fits, so compare with `<=`.
- When both markers reach the same person, that person still needs a boat. The loop runs while `light <= heavy`. The code then adds that weight to itself, but either result counts one boat and ends the loop.

### Cost

Sorting takes O(n log n) time. The walk takes O(n), because every step removes at least one person. The sorted copy takes O(n) space.
