class Solution {
    public int findSpecialInteger(int[] arr) {
        // The answer has more than a quarter of the places, so its run fills at least this many side by side.
        int size = arr.length / 4 + 1;
        for (int i = 0; i + size <= arr.length; i++) {
            int last = i + size - 1;
            if (arr[i] == arr[last]) return arr[i];
        }
        return -1;
    }
}
