## Walk from each start

A path is a chain of cells, one per letter, where each cell is a neighbour of the one before it and no cell appears twice. So the work splits by starting cell. Any cell holding the first letter can start a path, and the rest of the path depends only on the cells already used.

Scan the grid. At each cell that matches the first letter, start a walk with that cell marked as used. From a cell holding letter number k, try all eight neighbours. Skip any that are off the grid, already used, or hold a different letter from word[k]. For each neighbour that matches, step onto it, mark it used, and continue with the next letter. When every letter is placed, that walk is one path, so count 1. When a walk runs out of options, unmark the cell it came from and return to the step before.

On example 2, the grid has A in each corner and X everywhere else, and the word is AXA. Start at the top-left A. Step to the centre X. From there, the other three corner A's are neighbours, so that gives three paths. Going through the top middle X gives one more path, and through the left middle X one more. That is five paths from this corner, and the same from each of the four corners: 20 in all.

Complexity: each step has at most eight choices, and the word has at most eight letters, so each start explores at most 8^7 extensions. Overall the time is O(M*N*8^L), where L is the word length. The space is O(M*N) for the used marks, plus O(L) for the recursion. For these limits that is fast enough, and nothing simpler is known to be safe in general.
