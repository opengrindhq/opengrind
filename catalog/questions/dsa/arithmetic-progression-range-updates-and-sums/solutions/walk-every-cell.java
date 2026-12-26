class ProgressionArray {
    private final long[] arr;

    public ProgressionArray(int[] arr) {
        this.arr = new long[arr.length];
        for (int i = 0; i < arr.length; i++) {
            this.arr[i] = arr[i];
        }
    }

    public void update(int l, int r, int val) {
        for (int i = l - 1; i < r; i++) {
            arr[i] += val + (i - (l - 1));
        }
    }

    public long rangeSum(int l, int r) {
        long total = 0;
        for (int i = l - 1; i < r; i++) {
            total += arr[i];
        }
        return total;
    }
}
