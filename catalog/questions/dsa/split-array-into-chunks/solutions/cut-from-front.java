class Solution {
    public int[][] chunkArray(int[] nums, int size) {
        int[] rest = Arrays.copyOf(nums, nums.length);
        List<int[]> chunks = new ArrayList<>();
        while (rest.length > 0) {
            int end = Math.min(size, rest.length);
            chunks.add(Arrays.copyOfRange(rest, 0, end));
            // Copies everything that is left, every time.
            rest = Arrays.copyOfRange(rest, end, rest.length);
        }
        return chunks.toArray(new int[0][]);
    }
}
