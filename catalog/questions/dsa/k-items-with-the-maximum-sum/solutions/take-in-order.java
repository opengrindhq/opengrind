class Solution {
    public int kItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k) {
        int onesTaken = Math.min(k, numOnes);
        int negTaken = Math.max(0, k - numOnes - numZeros);
        return onesTaken - negTaken;
    }
}
