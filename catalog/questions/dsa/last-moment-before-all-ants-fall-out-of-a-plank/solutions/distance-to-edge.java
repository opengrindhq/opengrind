class Solution {
    public int getLastMoment(int n, int[] left, int[] right) {
        // Each ant falls at its own distance from the end it walks towards.
        int last = 0;
        for (int x : left) {
            last = Math.max(last, x);
        }
        for (int x : right) {
            last = Math.max(last, n - x);
        }
        return last;
    }
}
