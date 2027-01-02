class Solution {
    public int findFakeCoin(int[] prefixSums) {
        for (int i = 0; i < prefixSums.length; i++) {
            int total = prefixSums[i];
            if (total == i) return i;
        }
        return -1;
    }
}
