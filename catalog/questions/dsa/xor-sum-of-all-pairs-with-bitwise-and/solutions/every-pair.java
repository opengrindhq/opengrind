class Solution {
    public int xorSumOfAndPairs(int[] arr1, int[] arr2) {
        int result = 0;
        for (int a : arr1) {
            for (int b : arr2) {
                int product = a & b;
                result ^= product;
            }
        }
        return result;
    }
}
