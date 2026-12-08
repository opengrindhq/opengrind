class Solution {
    public List<String> generateBinaryNumbers(int n) {
        List<String> result = new ArrayList<>();
        Deque<Long> queue = new ArrayDeque<>();
        queue.add(1L);
        while (!queue.isEmpty()) {
            long x = queue.poll();
            if (x > n) break;
            result.add(Long.toBinaryString(x));
            queue.add(2 * x);
            queue.add(2 * x + 1);
        }
        return result;
    }
}
