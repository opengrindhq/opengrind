class Solution {
    public int maxChunksToSorted(int[] arr) {
        int chunks = 0, highest = -1;
        for (int i = 0; i < arr.length; i++) {
            highest = Math.max(highest, arr[i]);
            if (highest == i) {
                chunks++;
            }
        }
        return chunks;
    }
}
