class Solution {
    public int threeSumMulti(int[] arr, int target) {
        int n = arr.length;
        long total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int added = arr[i] + arr[j] + arr[k];
                    if (added == target) total++;
                }
            }
        }
        return (int) (total % 1000000007L);
    }
}
