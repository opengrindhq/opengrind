class Solution {
    public int findRoot(int[] encoded) {
        int total = 0;
        int i = 0;
        while (i < encoded.length) {
            total += encoded[i];
            int count = encoded[i + 1];
            for (int j = 0; j < count; j++) {
                total -= encoded[i + 2 + j];
            }
            i += 2 + count;
        }
        return total;
    }
}
