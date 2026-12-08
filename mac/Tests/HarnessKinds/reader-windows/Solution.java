class Solution {
    public int[] scan(ArrayReader reader) {
        int n = Math.max(reader.length() - 3, 0);
        int[] out = new int[n];
        for (int i = 0; i < n; i++) out[i] = reader.query(i, i + 1, i + 2, i + 3);
        return out;
    }
}
