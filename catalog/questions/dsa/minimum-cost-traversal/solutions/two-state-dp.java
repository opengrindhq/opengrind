class Solution {
    public int minCostTraversal(int[] a, int[] b, int aToB, int bToA) {
        int bestA = a[0], bestB = b[0];
        for (int i = 1; i < a.length; i++) {
            int newA = Math.min(bestA, bestB + bToA) + a[i];
            int newB = Math.min(bestB, bestA + aToB) + b[i];
            bestA = newA;
            bestB = newB;
        }
        return Math.min(bestA, bestB);
    }
}
