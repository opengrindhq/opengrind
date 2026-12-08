class Solution {
    public int minPrefixLength(int r, int unit, int[] arr) {
        if (arr.length == 0) return -1;
        long target = (long) r * unit;
        long total = 0;
        for (int i = 0; i < arr.length; i++) {
            total += arr[i];
            if (total >= target) return i + 1;
        }
        return 0;
    }
}
