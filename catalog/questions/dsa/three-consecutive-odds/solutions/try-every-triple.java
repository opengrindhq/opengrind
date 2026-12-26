class Solution {
    public boolean threeConsecutiveOdds(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    boolean neighbours = j == i + 1 && k == j + 1;
                    int odds = arr[i] % 2 + arr[j] % 2 + arr[k] % 2;
                    boolean found = neighbours && odds == 3;
                    if (found) return true;
                }
            }
        }
        return false;
    }
}
