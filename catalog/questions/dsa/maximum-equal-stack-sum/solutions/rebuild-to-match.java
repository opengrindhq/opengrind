class Solution {
    public int maxEqualSum(int[] stack1, int[] stack2, int[] stack3) {
        int best = 0;
        int total1 = 0;
        for (int item1 : stack1) {
            total1 += item1;
            // Build the other two up from the bottom until they reach total1.
            int total2 = 0, kept2 = 0;
            while (kept2 < stack2.length && total2 < total1) total2 += stack2[kept2++];
            int total3 = 0, kept3 = 0;
            while (kept3 < stack3.length && total3 < total1) total3 += stack3[kept3++];
            if (total2 == total1 && total3 == total1) best = total1;
        }
        return best;
    }
}
