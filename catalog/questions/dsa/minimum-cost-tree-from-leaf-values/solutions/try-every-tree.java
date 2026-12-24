class Solution {
    public int mctFromLeafValues(int[] arr) {
        int least = best(arr, 0, arr.length - 1);
        return least;
    }

    // Cheapest tree over the leaves at positions i through j.
    private int best(int[] arr, int i, int j) {
        if (i == j) return 0;
        int cheapest = Integer.MAX_VALUE;
        for (int k = i; k < j; k++) {
            // The root splits the leaves after position k.
            int before = best(arr, i, k);
            int after = best(arr, k + 1, j);
            int left = largest(arr, i, k);
            int right = largest(arr, k + 1, j);
            int join = left * right;
            int total = before + after + join;
            cheapest = Math.min(cheapest, total);
        }
        return cheapest;
    }

    private int largest(int[] arr, int from, int to) {
        int top = arr[from];
        for (int p = from + 1; p <= to; p++) {
            top = Math.max(top, arr[p]);
        }
        return top;
    }
}
