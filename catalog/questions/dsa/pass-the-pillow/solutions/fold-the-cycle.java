class Solution {
    public int passThePillow(int n, int time) {
        int cycle = 2 * (n - 1);
        int t = time % cycle;
        return 1 + Math.min(t, cycle - t);
    }
}
