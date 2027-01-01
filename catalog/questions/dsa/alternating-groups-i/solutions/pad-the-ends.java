class Solution {
    public int numberOfAlternatingGroups(int[] colors) {
        int n = colors.length;
        int[] padded = new int[n + 2];
        padded[0] = colors[n - 1];
        for (int i = 0; i < n; i++) padded[i + 1] = colors[i];
        padded[n + 1] = colors[0];
        int count = 0;
        for (int p = 1; p <= n; p++) {
            int left = padded[p - 1];
            int middle = padded[p];
            int right = padded[p + 1];
            if (middle != left && middle != right) {
                count++;
            }
        }
        return count;
    }
}
