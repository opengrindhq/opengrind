class Solution {
    public boolean hasPairWithSum(int[] arr, int k) {
        int n = arr.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = arr[i] + arr[j];
                if (total == k) return true;
            }
        }
        return false;
    }
}
