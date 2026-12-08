class Solution {
    public int countSmallerLeft(int[] arr, int k) {
        int count = 0;
        for (int i = 0; i < k; i++) {
            if (arr[i] < arr[k]) {
                count++;
            }
        }
        return count;
    }
}
