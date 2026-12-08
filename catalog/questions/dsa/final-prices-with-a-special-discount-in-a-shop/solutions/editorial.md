## Scan forward, then keep a stack of waiting items

The direct method looks forward from each item and stops at the first later price that is at most its own. That is correct. With at most 500 items it is about 125,000 comparisons at most, so it is fast enough here. Its time is O(n²) and its extra space is O(1).

The faster method walks the prices once, from left to right. It keeps a stack of items that are still waiting for a discount. The stack's prices never need to be searched: when a new price comes in, every waiting item priced at or above it has just found its discount. Those items are popped and their final price is set. Then the new item joins the waiting stack.

Walk through the first example, `prices = [5, 5, 2, 9]`:

| New price | Waiting before | Popped and settled | Waiting after |
|---|---|---|---|
| 5 (item 0) | none | none | [0] |
| 5 (item 1) | [0] | item 0: 5 − 5 = 0 | [1] |
| 2 (item 2) | [1] | item 1: 5 − 2 = 3 | [2] |
| 9 (item 3) | [2] | none | [2, 3] |

Items 2 and 3 never find a discount, so they keep their prices. The answer is `[0, 3, 2, 9]`.

Each item is pushed once and popped at most once, so the method is O(n) time and O(n) space.
