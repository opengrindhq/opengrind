class Solution {
    public int[] checkPresence(int[] arr, int[] queries) {
        int[] out = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int x = queries[q];
            int found = 0;
            for (int v : arr) {
                if (v == x) {
                    found = 1;
                    break;
                }
            }
            out[q] = found;
        }
        return out;
    }
}
