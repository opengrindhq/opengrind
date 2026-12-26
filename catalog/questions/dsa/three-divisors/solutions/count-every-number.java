class Solution {
    public boolean isThree(int n) {
        int count = 0;
        for (int d = 1; d <= n; d++) {
            int remainder = n % d;
            if (remainder == 0) count++;
        }
        return count == 3;
    }
}
