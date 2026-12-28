class Solution {
    public int[] resultArray(int[] nums) {
        int n = nums.length;
        int[] arr1 = new int[n];
        int[] arr2 = new int[n];
        int len1 = 0, len2 = 0;
        arr1[len1++] = nums[0];
        arr2[len2++] = nums[1];
        for (int i = 2; i < n; i++) {
            int x = nums[i];
            int big1 = 0, big2 = 0;
            for (int k = 0; k < len1; k++) {
                if (arr1[k] > x) big1++;
            }
            for (int k = 0; k < len2; k++) {
                if (arr2[k] > x) big2++;
            }
            if (big1 > big2 || (big1 == big2 && len1 <= len2)) {
                arr1[len1++] = x;
            } else {
                arr2[len2++] = x;
            }
        }
        int[] result = new int[n];
        System.arraycopy(arr1, 0, result, 0, len1);
        System.arraycopy(arr2, 0, result, len1, len2);
        return result;
    }
}
