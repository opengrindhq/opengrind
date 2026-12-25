## Pattern

Count once, then sort with a key that lists each team's counts in the order the rule reads them.

## Key insight

The rule only ever asks how often a team stood at each place, and those counts never change. So one pass over the votes fills a row for each team. The key is that row with a minus sign on every count, then the letter. Comparing two keys from the left is the rule itself.

## Questions that lead there

1. Show `question`. Which team should come first, and how do you know?
2. Three teams have one first place each. What does the rule look at next?
3. How would you decide between just two teams, straight from the votes? Show `recount`, then step through it.
4. Look at the list of comparisons. Which work was done more than once?
5. What could you write down about each team, so that you never go back to the votes?
6. What does one vote change in those rows? Show `tally`, then step through it.
7. A sort puts small things first. How can more votes become a smaller number?
8. Two rows can be the same all the way. What must the key end with? Show `key`, then step through it.
9. N had more second places than R. Why did that not matter?

## Traps

- **Looking only at first places.** Ask: "P and Q each have one first place. What does the rule say next?" Let them run `second-place-breaks`.
- **Leaving ties in the order of the first vote.** Ask: "Every count is the same. Who goes ahead, and does your code say so?" Let them run `full-tie`.
- **Reversing the whole sort.** Ask: "The reverse fixes the counts. What does it do to the letters?" Let them run `full-tie`.
- **Forgetting the direction.** Ask: "Does your sort put the most votes first or last?" Let them run `descending-votes`.

## Prerequisites

- Counting with a dictionary or map.
- Sorting with a key or a comparison of your own, and how two lists are compared from the left.
