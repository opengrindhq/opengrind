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
            int added = 0;
            if (x == y) {
                added++;
            } else {
                if (inB[x]) added++;
                if (inA[y]) added++;
            }
            common += added;
            result[i] = common;
        }
        return result;
    }
}
