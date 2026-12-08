## Compare each letter with the next one

Each letter has a value. Most letters are added. A letter is taken away only when the letter right after it is bigger, which is exactly the six subtraction pairs (IV, IX, XL, XC, CD, CM). So walk the numeral from left to right. For each letter, look at the next one. If the next is bigger, subtract this letter's value; otherwise add it. The last letter has no next one, so it is always added.

This reads each letter once and keeps one running total, so it takes O(n) time and O(1) extra space for the total.

Take `s = "XLII"`: the first X is smaller than the L after it, so X is taken away (-10). L is bigger than I, so it is added (+50). The first I is not smaller than the second I, so it is added (+1). The last I is added (+1). The total is -10 + 50 + 1 + 1 = 42.
