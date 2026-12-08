## Replay every game

Start from the empty board and play every legal game. X places a mark when the two players have placed the same number of marks, and O places one otherwise. A game that has been won takes no more marks. Every board reached along the way is a valid state, and a board is valid exactly when some legal game reaches it. So collect all reached boards and look the input up.

This is correct. It is also far more work than the rules need. There are 5,478 reachable boards, each with up to nine moves to try, and the search repeats that work on every call.

## Check the counts and the winners

Two facts about the game settle the question.

1. X moves first, so X has as many marks as O, or exactly one more.
2. A game stops on the move that completes a line. So only the player who made the last move can have a line. If X has a line, X made the last move and has one more mark than O. If O has a line, the counts are equal. Both players cannot have lines, because the game would have stopped at the first one.

The check is: the counts must fit the turn order, there must not be two winners, and each winner's count must match the rule above. Each board needs one pass over nine squares and eight lines, so the work is O(1) time and O(1) space.

Take `["XXX", "OOO", "   "]`. The counts are 3 and 3, which fit the turn order, but both players have a line. The answer is `false`. Take `["XXX", "OO ", "   "]` instead. X has 3 and O has 2, and X has the line, so the answer is `true`.
