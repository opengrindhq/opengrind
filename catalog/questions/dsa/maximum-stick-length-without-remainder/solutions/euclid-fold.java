class Solution {
    public int maxStickLength(int[] lengths) {
        int best = 0;
        for (int x : lengths) {
            int a = best, b = x;
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            best = a;
        }
        return best;
    }
}
