class Solution {
    public int numberOfAlternatingGroups(int[] colors) {
        int n = colors.length;
        int count = 0;
        for (int i = 0; i < n; i++) {
            int left = colors[(i - 1 + n) % n];
            int right = colors[(i + 1) % n];
            if (colors[i] != left && colors[i] != right) {
                count++;
            }
        }
        return count;
    }
}
