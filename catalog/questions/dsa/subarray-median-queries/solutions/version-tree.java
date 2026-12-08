class Solution {
    private int[] left, right, count;
    private int size;

    public int[] subarrayMedians(int[] arr, int[] starts, int[] ends) {
        int[] sorted = arr.clone();
        Arrays.sort(sorted);
        int[] values = new int[sorted.length];
        int m = 0;
        for (int i = 0; i < sorted.length; i++) {
            if (i == 0 || sorted[i] != sorted[i - 1]) {
                values[m++] = sorted[i];
            }
        }
        int top = m - 1;
        int cap = arr.length * 20 + 5;
        left = new int[cap];
        right = new int[cap];
        count = new int[cap];
        size = 1;
        int[] roots = new int[arr.length + 1];
        for (int i = 0; i < arr.length; i++) {
            int rank = Arrays.binarySearch(values, 0, m, arr[i]);
            roots[i + 1] = insert(roots[i], 0, top, rank);
        }
        int[] answers = new int[starts.length];
        for (int q = 0; q < starts.length; q++) {
            int a = roots[starts[q] - 1];
            int b = roots[ends[q]];
            int len = ends[q] - starts[q] + 1;
            int k = (len + 1) / 2;
            int lo = 0, hi = top;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int inLeft = count[left[b]] - count[left[a]];
                if (k <= inLeft) {
                    a = left[a];
                    b = left[b];
                    hi = mid;
                } else {
                    k -= inLeft;
                    a = right[a];
                    b = right[b];
                    lo = mid + 1;
                }
            }
            answers[q] = values[lo];
        }
        return answers;
    }

    private int insert(int prev, int lo, int hi, int pos) {
        int node = size++;
        left[node] = left[prev];
        right[node] = right[prev];
        count[node] = count[prev] + 1;
        if (lo < hi) {
            int mid = (lo + hi) / 2;
            if (pos <= mid) {
                left[node] = insert(left[prev], lo, mid, pos);
            } else {
                right[node] = insert(right[prev], mid + 1, hi, pos);
            }
        }
        return node;
    }
}
