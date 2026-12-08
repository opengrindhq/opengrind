class Solution {
    public int[] checkPresence(int[] arr, int[] queries) {
        int[] out = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int x = queries[q];
            int lo = 0, hi = arr.length - 1, found = 0;
            while (lo <= hi) {
                int mid = lo + (hi - lo) / 2;
                if (arr[mid] == x) {
                    found = 1;
                    break;
                }
                if (arr[mid] < x) lo = mid + 1;
                else hi = mid - 1;
            }
            out[q] = found;
        }
        return out;
    }
}
