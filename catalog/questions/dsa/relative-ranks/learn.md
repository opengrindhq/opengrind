## Pattern

Find each item's place in an ordering, then turn the place into a label.

## Key insight

The label depends only on the place, and the place depends only on how many scores are higher. Once you know the order from highest to lowest, each athlete's place is the position in that order. Keep the original index with each score, so the labels go back to the right athletes.

## Questions that lead there

1. Who gets gold? How do you find that athlete in a list that is in no order?
2. After gold, who gets silver, and how is that decided?
3. Which places get medal names, and which get numbers?
4. If you walk the places in order, how do you know which athlete each one belongs to?
5. Could you find each place by scanning the whole list once per place? What would that cost for 10,000 athletes?

## Traps

- **Off-by-one on the number labels.** Ask: "What is the label for the fourth place?" Let them run `fourth-place-label`.

## Prerequisites

- Ordering a list of numbers with their original positions attached.
- Writing a number as text.
