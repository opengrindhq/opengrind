class Solution {
    public int maxGcdPair(int[] nums) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        int[] count = new int[top + 1];
        for (int x : nums) count[x]++;
        for (int d = top; d >= 1; d--) {
            int total = 0;
            for (int m = d; m <= top; m += d) {
                total += count[m];
                if (total >= 2) break;
            }
            if (total >= 2) return d;
        }
        return 1;
    }
}
