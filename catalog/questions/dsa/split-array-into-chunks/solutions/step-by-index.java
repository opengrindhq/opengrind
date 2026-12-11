class Solution {
    public int[][] chunkArray(int[] nums, int size) {
        int n = nums.length;
        int count = (n + size - 1) / size;
        int[][] chunks = new int[count][];
        for (int i = 0; i < count; i++) {
            int start = i * size;
            int end = Math.min(start + size, n);
            chunks[i] = Arrays.copyOfRange(nums, start, end);
        }
        return chunks;
    }
}
