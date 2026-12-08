class Solution {
    public int[] sortBiotonic(int[] values) {
        int left = 0, right = values.length - 1, k = 0;
        int[] out = new int[values.length];
        while (left <= right) {
            if (values[left] <= values[right]) out[k++] = values[left++];
            else out[k++] = values[right--];
        }
        return out;
    }
}
