class Solution {
    public boolean hasTriplet(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++) {
                int total = arr[i] + arr[j];
                for (int k = 0; k < n; k++)
                    if (i != j && i != k && j != k && arr[k] == total) return true;
            }
        return false;
    }
}
