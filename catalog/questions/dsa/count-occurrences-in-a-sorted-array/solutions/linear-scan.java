class Solution {
    public int countOccurrences(int[] arr, int target) {
        int count = 0;
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            if (value == target) count++;
        }
        return count;
    }
}
