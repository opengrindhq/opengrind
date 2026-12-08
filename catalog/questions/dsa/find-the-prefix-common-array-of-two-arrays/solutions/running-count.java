class Solution {
    public int[] findThePrefixCommonArray(int[] a, int[] b) {
        int n = a.length;
        boolean[] inA = new boolean[n + 1];
        boolean[] inB = new boolean[n + 1];
        int common = 0;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int x = a[i], y = b[i];
            inA[x] = true;
            inB[y] = true;
            if (x == y) {
                common++;
            } else {
                if (inB[x]) common++;
                if (inA[y]) common++;
            }
            result[i] = common;
        }
        return result;
    }
}
