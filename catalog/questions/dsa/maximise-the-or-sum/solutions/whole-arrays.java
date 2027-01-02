class Solution {
    public int maxOrSum(int[] arr1, int[] arr2) {
        int a = 0;  // the OR of arr1 so far
        int b = 0;  // the OR of arr2 so far
        for (int i = 0; i < arr1.length; i++) {
            a |= arr1[i];
            b |= arr2[i];
        }
        return a + b;
    }
}
