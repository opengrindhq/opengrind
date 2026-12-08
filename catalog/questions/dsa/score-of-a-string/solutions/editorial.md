## Add up the neighbouring gaps

Each pair of letters that sit next to each other adds a gap to the score. The gap is the absolute difference between their character codes. The score is the sum of all those gaps, so you can keep one running total as you go.

Walk through the word from the second letter to the last. At each letter, take its code, subtract the code of the letter before it, and take the absolute value. Add that to the total. The absolute value matters: without it, a drop from one letter to the next would cancel out a rise, and the score would come out wrong.

Take `ace`, with codes 97, 99 and 101. The first step is |99 - 97| = 2, so the total is 2. The second step is |101 - 99| = 2, so the total is 4. Return 4.

The loop runs once for each neighbouring pair, which is one less than the length of the word. The work is O(n) time, where n is the length of the word. Only the running total and the previous letter are kept, so the extra space is O(1).
