class Solution {
    public int nextBalancedNumber(int n) {
        for (int x = n + 1;; x++) {
            int[] count = new int[10];
            for (int y = x; y > 0; y /= 10) count[y % 10]++;
            boolean ok = true;
            for (int d = 0; d < 10; d++) {
                if (count[d] != 0 && count[d] != d) {
                    ok = false;
                    break;
                }
            }
            if (ok) return x;
        }
    }
}
