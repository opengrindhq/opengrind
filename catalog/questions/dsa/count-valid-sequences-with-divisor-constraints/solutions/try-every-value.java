class Solution {
    private int[] filled;
    private int n;

    private boolean fits(int[] arr, int position, int value) {
        if (arr[position - 1] != -1 && arr[position - 1] != value) return false;
        for (int k = 1; k < position; k++) {
            if (position % k == 0 && value % k != filled[k]) return false;
        }
        return true;
    }

    private long fill(int[] arr, int position) {
        if (position > n) return 1;
        long count = 0;
        for (int value = 0; value < position; value++) {
            if (fits(arr, position, value)) {
                filled[position] = value;
                count += fill(arr, position + 1);
            }
        }
        filled[position] = -1;
        return count;
    }

    public int countNiceSequences(int[] arr) {
        final long MOD = 1000000007L;
        n = arr.length;
        filled = new int[n + 1];
        Arrays.fill(filled, -1);
        long total = fill(arr, 1);
        return (int) (total % MOD);
    }
}
