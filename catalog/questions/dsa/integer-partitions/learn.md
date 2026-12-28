## Pattern

Backtracking: build an answer one part at a time, go deeper, then take the part back and try the next. Fix the order of the parts, so each answer is built once.

## Key insight

Any set of parts has exactly one order from small to large. If the next part is never smaller than the last one, only that order gets built. So no partition repeats, and none is missed.

## Questions that lead there

1. Show `question`. Why is 2 + 1 + 1 not in the list to return?
2. How would you find every sum with no cleverness at all? What does each step need to know?
3. Show `orders`, then step through it. What does each box hold, and what does each line do?
4. Which path is the first orange one? Which earlier path had the same parts?
5. If every partition is built from its smallest part up, how many ways are there to build 1, 1, 2?
6. So after taking a 2, which parts may come next? And after a 1?
7. Show `in-order`, then step through it. What was in each crossed branch of the first tree?
8. When 1 is left after a 2, why is it safe to give up?
9. Why does the next call start at the same part, and not one higher?
10. All the calls share one list of parts. What must a call do before it tries its next part? What must it do before it saves the list?

## Traps

- **Starting again from 1 at every step.** Ask how many times the parts 1, 1, 2 come out. Let them run `example-2`.
- **Starting one higher after each part.** Ask whether a part may repeat. Let them run `example-2`.
- **Saving the shared list without a copy.** Ask what every saved list holds once the search is over. Let them run `example-2`.
- **Letting only small parts repeat.** Ask for a partition of 6 with two equal parts. Let them run `six`.
- **Capping the size of a part.** Ask what the biggest part of 13 can be. Let them run `thirteen`.

## Prerequisites

- Recursion, and how each call keeps its own amount left.
- A list that grows as a search goes deeper and shrinks as it comes back.
