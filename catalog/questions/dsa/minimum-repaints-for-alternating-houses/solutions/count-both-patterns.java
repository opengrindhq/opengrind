class Solution {
    public int minRepaints(int[] color) {
        int mismatches = 0;
        for (int i = 0; i < color.length; i++) {
            if (color[i] != i % 2) mismatches++;
        }
        return Math.min(mismatches, color.length - mismatches);
    }
}
