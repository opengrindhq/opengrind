class Solution {
    public long countOperationsToEmptyArray(int[] nums) {
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        for (int value : nums) queue.addLast(value);
        int[] values = nums.clone();
        Arrays.sort(values);
        long operations = 0;
        for (int smallest : values) {
            long rotations = 0;
            while (queue.peekFirst() != smallest) {
                queue.addLast(queue.pollFirst());
                rotations++;
            }
            queue.pollFirst();
            operations += rotations + 1;
        }
        return operations;
    }
}
