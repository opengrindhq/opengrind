class Solution {
    public int peakIndexInMountainArray(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n; i++) {
            // Each check stops at the first pair that breaks it.
            boolean rising = true, falling = true;
            for (int j = 0; j < i && rising; j++) rising = arr[j] < arr[j + 1];
            for (int j = i; j < n - 1 && falling; j++) falling = arr[j] > arr[j + 1];
            if (rising && falling) return i;
        }
        return -1;
    }
}
