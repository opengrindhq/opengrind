class Solution {
    public int[] subarrayMedians(int[] arr, int[] starts, int[] ends) {
        int[] sorted = arr.clone();
        Arrays.sort(sorted);
        int[] values = new int[sorted.length];
        int distinct = 0;
        for (int i = 0; i < sorted.length; i++) {
            if (i == 0 || sorted[i] != sorted[i - 1]) {
                values[distinct++] = sorted[i];
            }
        }
        int top = distinct - 1;
        // Node 0 is the empty tree: it is its own left and right child.
        // Each value adds at most 18 nodes, since 100,000 values halve 17 times.
        int capacity = arr.length * 20 + 5;
        int[] left = new int[capacity];
        int[] right = new int[capacity];
        int[] count = new int[capacity];
        int size = 1;
        // Each value makes new nodes for the ranges that hold it, and links to old nodes for the rest.
        int[] roots = new int[arr.length + 1];
        for (int i = 0; i < arr.length; i++) {
            int pos = Arrays.binarySearch(values, 0, distinct, arr[i]);
            int old = roots[i], low = 0, high = top;
            roots[i + 1] = size;
            while (true) {
                int node = size++;
                left[node] = left[old];
                right[node] = right[old];
                count[node] = count[old] + 1;
                if (low == high) {
                    break;
                }
                int middle = (low + high) / 2;
                if (pos <= middle) {
                    left[node] = size;  // the node the next pass makes
                    old = left[old];
                    high = middle;
                } else {
                    right[node] = size;
                    old = right[old];
                    low = middle + 1;
                }
            }
        }
        int[] answers = new int[starts.length];
        for (int q = 0; q < starts.length; q++) {
            int before = roots[starts[q] - 1];
            int upto = roots[ends[q]];
            int length = ends[q] - starts[q] + 1;
            int k = (length + 1) / 2;
            int lo = 0, hi = top;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int uptoEnd = count[left[upto]];
                int beforeStart = count[left[before]];
                int inLeft = uptoEnd - beforeStart;
                if (k <= inLeft) {
                    before = left[before];
                    upto = left[upto];
                    hi = mid;
                } else {
                    k -= inLeft;
                    before = right[before];
                    upto = right[upto];
                    lo = mid + 1;
                }
            }
            answers[q] = values[lo];
        }
        return answers;
    }
}
