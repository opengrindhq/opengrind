class Solution {
    public int[] findPositions(int[] a, int[] b) {
        int n = b.length;
        int[] where = new int[n + 1];
        for (int j = 0; j < n; j++) where[b[j]] = j + 1;
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) result[i] = where[a[i]];
        return result;
    }
}
