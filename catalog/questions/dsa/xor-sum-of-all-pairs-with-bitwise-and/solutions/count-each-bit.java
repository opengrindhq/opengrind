class Solution {
    public int xorSumOfAndPairs(int[] arr1, int[] arr2) {
        int highest = 0;
        for (int a : arr1) highest = Math.max(highest, a);
        for (int b : arr2) highest = Math.max(highest, b);
        int result = 0;
        for (int bit = 0; (highest >> bit) > 0; bit++) {
            int place = 1 << bit;
            long ones1 = 0, ones2 = 0;
            for (int a : arr1) ones1 += a >> bit & 1;
            for (int b : arr2) ones2 += b >> bit & 1;
            // A pair keeps this bit only when both of its numbers have it.
            long pairs = ones1 * ones2;
            if (pairs % 2 == 1) result += place;
        }
        return result;
    }
}
