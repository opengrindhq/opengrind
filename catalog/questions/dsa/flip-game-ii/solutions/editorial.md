## Try every move and every reply

Play the game recursively. From a position, try each pair of neighbouring pluses. The position is winning for the player to move if some move leaves the opponent in a losing position. A position with no moves is losing. Correct, but the search tree grows exponentially with the length, so it is too slow for 60 pluses.

## Search with a table of seen positions

Do the same search, but store the answer for each position string. Different move orders often reach the same string, and each one is worked out once. This is faster on many inputs, but the number of distinct positions can still be large for long runs of pluses.

## Score each block and combine

Blocks of pluses separated by minuses never affect each other. A move only ever touches one block, and it splits that block into two smaller blocks, one on each side of the two new minuses. So a block's worth depends only on its length.

Give each length a score. A block of length 0 or 1 has score 0, since no move fits. For a block of length `n`, the moves split it into parts of length `i` and `n - 2 - i`, for `i` from 0 to `n - 2`. Collect the XOR of the two parts' scores for each split. The score of the block is the smallest number not in that set.

For the whole string, XOR the scores of all blocks. A result of zero means the second player can always answer, so the first player loses. Any other result means the first player can win.

Walk through `+-++-`. The blocks are `+` (length 1) and `++` (length 2). Scores: length 0 and 1 are 0, and length 2 can split only into 0 and 0, so its set is {0} and its score is 1. The total is 0 XOR 1 = 1, which is not zero, so the first player wins. The winning move is the pair in the second block.

Scoring costs O(n^2) time over all lengths up to `n`, and combining the blocks is O(n). The extra space is O(n).
