## Pattern

Dynamic programming down the rows of a grid, where a sweep from each side carries the best score along the row.

## Key insight

One column further costs every score from that side exactly one point, so the best of them stays the best. Each column needs only its neighbour's result, less one, and its own score.

## Questions that lead there

1. Show `question`. What does each move between two rows cost here?
2. Is the largest value in the first row always a good pick? What could go wrong further down?
3. Suppose you know the best score that ends at each column of a row. How would you score one cell in the next row? Show `every-column`, then step through it.
4. How many moves is that for two rows of 50,000 columns?
5. Show `one-less`, up to row 1, column 2. How do the blue numbers differ from the grey ones above them?
6. So if you know the largest grey number, what do you need for the largest blue one?
7. What two scores do you compare at each column? Show `left-sweep`, then step through it.
8. In row 0, column 2 ends up with 3. Which score could bring it more, that this walk never saw? Show `right-sweep`.
9. What do you add up to get the new score of a cell? Show `add-row`, then step through it.
10. What happens with the new scores if there is another row?

## Traps

- **Taking the best cell row by row.** Ask: "If you start on the 5, how far is the 9 in the next row?" Let them run `greedy-start`.
- **Moving one column at most.** Ask: "Is a move of two columns ever worth its cost?" Let them run `far-jump`.
- **Sweeping from the left only.** Ask: "Which way did the best score travel?" Let them run `example-4`.
- **Forgetting the cost of a move.** Ask: "What do you lose between the two nines?" Let them run `ignore-cost`.
- **Keeping scores in 32 bits,** in C++ or Java. Ask how large the total can grow. Let them run `large-tall`.

## Prerequisites

- Reading a grid row by row.
- Keeping the largest value seen so far in one pass over a list.
