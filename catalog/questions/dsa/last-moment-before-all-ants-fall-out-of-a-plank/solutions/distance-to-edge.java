class Solution {
    public int getLastMoment(int n, int[] left, int[] right) {
        // Each ant falls at its own distance from the end it walks towards.
        int last = 0;
        for (int x : left) {
            int fall = x;
            last = Math.max(last, fall);
        }
        for (int x : right) {
            int fall = n - x;
            last = Math.max(last, fall);
        }
        return last;
    }
}
