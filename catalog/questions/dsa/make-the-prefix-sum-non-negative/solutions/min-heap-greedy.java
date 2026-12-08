class Solution {
    public int minOperations(int[] nums) {
        PriorityQueue<Integer> negatives = new PriorityQueue<>();
        long total = 0;
        int count = 0;
        for (int x : nums) {
            total += x;
            if (x < 0) negatives.add(x);
            while (total < 0) {
                total -= negatives.poll();
                count++;
            }
        }
        return count;
    }
}
