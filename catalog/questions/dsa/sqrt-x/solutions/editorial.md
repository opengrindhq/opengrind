## Count up until it's too big

Start at zero. While the next whole number's square still fits in `x`, move to it. The last number that fitted is the answer.

This is correct and simple. The answer is at most 46,340, so it takes about that many steps at most. At this size that is quick, so counting up is a fine first idea to say aloud. But the steps grow with the root itself, and a halving search grows only with the number of bits in `x`.

## Halve the range of possible roots

The square of a guess only grows as the guess grows. So the question "does this guess's square fit in `x`?" is yes for a while and then no. Find where it flips.

Keep a low and a high guess, starting at zero and `x`. Check the middle guess. If its square fits, record it as the best answer so far and search higher. If not, search lower. When the low passes the high, the best recorded guess is the answer.

Walking `x = 26`: the range is 0 to 26. The middle 13 is too big, so high becomes 12. Then 6 is too big, so high becomes 5. Then 2 fits, so it is recorded and low becomes 3. Then 4 fits and is recorded, and low becomes 5. Then 5 fits and is recorded, and low becomes 6. The range is empty, so the answer is 5.

This takes O(log x) steps, each doing one multiplication, and uses constant space. The guess is squared, so in a fixed-width integer use a wider type, or keep the high end small.
