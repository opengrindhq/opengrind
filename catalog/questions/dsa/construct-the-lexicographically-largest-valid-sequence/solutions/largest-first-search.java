class Solution {
    public int[] constructDistancedSequence(int n) {
        int size = 2 * n - 1;
        int[] seq = new int[size];
        boolean[] used = new boolean[n + 1];
        place(0, n, seq, used);
        return seq;
    }

    // Fill from pos onward; true once every position is filled.
    private boolean place(int pos, int n, int[] seq, boolean[] used) {
        int size = seq.length;
        if (pos == size) return true;
        if (seq[pos] != 0) return place(pos + 1, n, seq, used);
        for (int v = n; v >= 1; v--) {
            if (used[v]) continue;
            if (v == 1) {
                seq[pos] = 1;
                used[1] = true;
                if (place(pos + 1, n, seq, used)) return true;
                seq[pos] = 0;
                used[1] = false;
            } else {
                int second = pos + v;
                if (second < size && seq[second] == 0) {
                    seq[pos] = v;
                    seq[second] = v;
                    used[v] = true;
                    if (place(pos + 1, n, seq, used)) return true;
                    seq[pos] = 0;
                    seq[second] = 0;
                    used[v] = false;
                }
            }
        }
        return false;
    }
}
