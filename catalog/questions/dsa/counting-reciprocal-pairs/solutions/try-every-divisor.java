class Solution {
    public int countPairs(int n) {
        int square = n * n;
        int count = 0;
        for (int d = 1; d <= square; d++) {
            if (square % d == 0) {
                count++;  // one more pair: the x and y below
                int partner = square / d;
                int x = n + d;
                int y = n + partner;
            }
        }
        return count;
    }
}
