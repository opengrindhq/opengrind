## Try every line of play

From the first pile, try taking 1, 2 or 3 piles. Then the other player faces the rest of the row and does the same. Keep the move that leaves the player to move the best lead once the row is empty. Each turn has up to three choices, so the number of full games grows exponentially, at most 3^n. That is correct but far too slow for 50,000 piles.

## Remember answers while recursing

The same starting pile comes up again and again in different lines. Store each pile's answer the first time it is worked out, and reuse it. There are only n starting piles, so the time is O(n).

The recursion goes as deep as the row is long, though. Every pile adds a call to the stack, so a row of 50,000 piles needs 50,000 calls waiting at once. Many languages' default stacks cannot hold that many.

## Fill the table from the end

Let `lead[i]` be how far ahead the player to move can finish from pile `i` onward. Taking piles `i` to `i + k - 1` gains their total, then the other player moves from the rest. So the lead is that total minus `lead[i + k]`. Work backwards from the end, so every `lead[i + k]` is known when it is needed.

On `[5, -3, 8, 1]`:

| Pile | Options (piles taken: result) | Lead from here |
|---|---|---|
| 3 (value 1) | 1: 1 − 0 | 1 |
| 2 (value 8) | 1: 8 − 1 = 7; 2: 9 − 0 = 9 | 9 |
| 1 (value −3) | 1: −3 − 9 = −12; 2: 5 − 1 = 4; 3: 6 − 0 = 6 | 6 |
| 0 (value 5) | 1: 5 − 6 = −1; 2: 2 − 9 = −7; 3: 10 − 1 = 9 | 9 |

The lead at pile 0 is 9, so Alice wins. The answer is "Alice" when that lead is positive, "Bob" when it is negative, and "Tie" when it is zero.

Each pile looks at three options, so the work is O(n) time and O(n) space.
