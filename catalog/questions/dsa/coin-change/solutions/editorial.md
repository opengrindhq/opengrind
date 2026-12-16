## Try every coin first, recursively

To pay an amount, try each coin that fits as the first one. Then pay what is left the same way, and keep the smallest total. Zero takes no coins. A remainder that no coin fits into can't be paid.

Taking the biggest coin each time looks like the shortcut, and it fails. With coins 1, 3 and 4 and amount 6, the biggest coin first pays 4 + 1 + 1, three coins. But 3 + 3 pays it with two. So every coin has to be tried as a choice.

Trying every coin explores every order of every combination, so the time grows exponentially with the amount. The same remainder comes up on many branches, and each time its whole branch is worked out again. Remembering answers stops that repeat work.

## Recursion with memoization

Keep the same recursion, but store each remainder's answer the first time it is solved. Store "can't be paid" too. Different orders of coins reach the same remainder. On the first example, paying 2 and then 5 leaves 20, and so does paying 5 and then 2. The second visit reads the stored answer.

There are at most amount + 1 remainders, and each one tries every coin once: O(amount · n) time and O(amount) space. The recursion still goes as deep as the amount, so a big amount with a coin of 1 can run past the stack's limit. A table has no recursion at all.

## Bottom-up table over amounts

Fill a table from amount 0 upward instead. Start with 0 coins for amount 0. Fill every other entry with "can't be paid", the value amount + 1: no real answer needs more coins than the amount. Then each amount tries every coin that fits.

Each entry is one more than the best entry a coin back. Every entry only needs smaller ones, so each is ready before it is read.

On the second example, with coins 4 and 6 and amount 9, the table reads like this. Amounts 4 and 6 take one coin each. Amount 8 reads the entry for 4 and adds one coin. Amount 9 has no coin that leaves a payable amount, so it keeps "can't be paid", and the answer is -1.

Filling with 0 or with -1 makes every unreachable amount look like a free payment. The minus-one test catches the -1 version: the table then reports a payment that doesn't exist.

O(amount · n) time and O(amount) space, with no recursion.

## Breadth-first search over amounts

Treat each amount as a place, and each coin as one step down from it. The fewest coins is then the fewest steps from the amount to zero. A breadth-first search tries every amount one level at a time, so the first level that reaches zero gives the answer. The table fills every amount, even those a short search never needs.

Put each amount in the queue once, when it is first seen. Otherwise the same amount is queued many times.

Each pass takes one level off the front of the queue. On the second example the queue empties without reaching zero, so the answer is -1. When a payment exists, the search stops at the first level that reaches zero, so it can finish before the table does.

O(amount · n) time and O(amount) space in the worst case, the same as the table.
