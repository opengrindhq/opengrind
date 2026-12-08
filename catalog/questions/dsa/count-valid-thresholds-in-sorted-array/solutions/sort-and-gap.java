class Solution {
    public int countValidThresholds(int[] complexities, int a, int b) {
        int[] values = complexities.clone();
        Arrays.sort(values);
        return values[b] - values[b - 1];
    }
}
