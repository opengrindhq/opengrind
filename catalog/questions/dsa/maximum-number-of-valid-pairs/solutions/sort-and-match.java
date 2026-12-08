class Solution {
    public int maxValidPairs(int[] arr1, int[] arr2, int d) {
        Arrays.sort(arr1);
        Arrays.sort(arr2);
        int i = 0, count = 0;
        for (int y : arr2) {
            while (i < arr1.length && arr1[i] < y - d) {
                i++;
            }
            if (i < arr1.length && arr1[i] <= y) {
                count++;
                i++;
            }
        }
        return count;
    }
}
