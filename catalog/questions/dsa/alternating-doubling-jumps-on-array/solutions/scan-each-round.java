class Solution {
    public int[] alternatingDoublingJumps(int[] arr, int start, int x) {
        int[] a = arr.clone();
        int n = a.length;
        int p = start;
        boolean goLeft = true;
        while (true) {
            int value = a[p];
            int target = 2 * value;
            int found = -1;
            if (goLeft) {
                for (int k = p - 1; k >= 0; k--) {
                    if (a[k] == target) { found = k; break; }
                }
            } else {
                for (int k = p + 1; k < n; k++) {
                    if (a[k] == target) { found = k; break; }
                }
            }
            if (found < 0) return a;
            int raised = value + x;
            a[p] = raised;
            p = found;
            goLeft = !goLeft;
        }
    }
}
