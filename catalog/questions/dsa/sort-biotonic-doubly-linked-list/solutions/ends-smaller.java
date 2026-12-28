class Solution {
    public int[] sortBiotonic(int[] values) {
        int left = 0, right = values.length - 1;  // the head and the tail
        int[] result = new int[values.length];
        int size = 0;
        while (left <= right) {
            int first = values[left];
            int last = values[right];
            // The waiting values still have one peak, so the smallest is at one of the two ends.
            if (first <= last) {
                result[size++] = first;
                left++;  // on to the next node
            } else {
                result[size++] = last;
                right--;  // back to the previous node
            }
        }
        return result;
    }
}
