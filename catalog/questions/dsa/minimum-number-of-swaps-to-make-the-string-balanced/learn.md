## Pattern

One left-to-right scan that counts what cannot be matched, and then a short calculation from that count.

## Key insight

After a scan, the brackets that cannot be matched are all closing ones. A swap can move an opening bracket in front of two of them, so the number of swaps is about half that count.

## Questions that lead there

1. Scanning left to right, when does a closing bracket have nothing to match?
2. If the string has one unmatched closing bracket, can it be balanced without a swap?
3. How many unmatched closing brackets can one swap fix at once?
4. If you have three unmatched closing brackets, how many swaps do you need, and why is the answer not three?
5. What does the scan's count tell you when you round the half?

## Traps

- **Charging a full swap for each closer.** Ask: "How many closing brackets does one swap move past?" Let them run `two-closers`.
- **Rounding the half down.** Ask: "With one unmatched closer left over, is one swap enough?" Let them run `flip-pair`.

## Prerequisites

- Scanning a string once while keeping a count.
- Brackets: balanced and unbalanced strings, and matching pairs.
