## Name each island by its smallest shape

Find the islands with a flood fill. Start at a land cell, visit every land cell that touches it side to side or top to bottom, and collect the cells. Mark each cell as seen so no island is visited twice.

To compare shapes, give each island a name that doesn't depend on where it sits or how it is turned. There are eight ways to turn and flip a shape: four quarter turns, each with or without a flip. For each of the eight copies, move its cells so the smallest row and the smallest column are both 0. Sort the cells and write them as one key. The island's name is the smallest of its eight keys.

Two islands are the same shape exactly when their names match. Put every name in a set. The size of the set is the answer.

On the second example, the 8 by 8 grid, there are three islands of four cells each. The left L and the right J are mirror images, so a flip turns one into the other. Their eight keys include the same smallest key, so they get one name. The zigzag's smallest key is different. The set holds two names, and the answer is 2.

Each cell is visited once by the flood fill. Each island of `k` cells is copied and sorted eight times, which costs `O(k log k)`. Over the whole grid that is O(mn log(mn)) time, and O(mn) space for the cells and the seen marks.
