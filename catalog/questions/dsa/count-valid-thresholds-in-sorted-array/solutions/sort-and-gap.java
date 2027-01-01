class Solution {
    public int countValidThresholds(int[] complexities, int a, int b) {
        int[] values = complexities.clone();
        Arrays.sort(values);
        int lower = values[b - 1];  // the largest value that must be below X
        int upper = values[b];  // the smallest value that must not be: X may equal it
        int count = upper - lower;
        return count;
    }
}
