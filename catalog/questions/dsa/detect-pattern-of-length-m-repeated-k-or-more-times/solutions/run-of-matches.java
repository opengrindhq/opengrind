class Solution {
    public boolean containsPattern(int[] arr, int m, int k) {
        int needed = m * (k - 1);
        int run = 0;
        for (int i = 0; i + m < arr.length; i++) {
            if (arr[i] == arr[i + m]) {
                run++;
                if (run >= needed) {
                    return true;
                }
            } else {
                run = 0;
            }
        }
        return false;
    }
}
