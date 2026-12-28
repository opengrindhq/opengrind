class Solution {
    public boolean hasWindowWithSum(int[] arr, int k, int target) {
        for (int start = 0; start + k <= arr.length; start++) {
            long total = 0;  // every number of this run, from scratch
            for (int i = start; i < start + k; i++) total += arr[i];
            if (total == target) return true;
        }
        return false;
    }
}
