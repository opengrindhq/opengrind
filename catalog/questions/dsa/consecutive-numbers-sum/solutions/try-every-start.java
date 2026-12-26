class Solution {
    public int consecutiveNumbersSum(int n) {
        // Try every starting number, adding consecutive numbers until the sum reaches n.
        int count = 0;
        for (int start = 1; start <= n; start++) {
            int total = 0, term = start;
            while (total < n) {
                total += term;
                term++;
            }
            if (total == n) {
                count++;
            }
        }
        return count;
    }
}
