class Solution {
    public int canSortByParitySwaps(int[] arr) {
        arr = arr.clone();
        for (int i = 1; i < arr.length; i++) {
            // Walk the value at i left, past every bigger value.
            for (int j = i; j > 0; j--) {
                int left = arr[j - 1], right = arr[j];
                if (left <= right) break;
                if (left % 2 == right % 2) return 0; // out of order, and this pair may never swap
                arr[j - 1] = right;
                arr[j] = left;
            }
        }
        return 1;
    }
}
