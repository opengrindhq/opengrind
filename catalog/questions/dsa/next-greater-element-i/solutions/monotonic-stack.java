class Solution {
    public int[] nextGreaterElement(int[] nums1, int[] nums2) {
        Map<Integer, Integer> nextGreater = new HashMap<>();
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int value : nums2) {
            while (!waiting.isEmpty() && waiting.peek() < value) {
                nextGreater.put(waiting.pop(), value);
            }
            waiting.push(value);
        }
        int[] answer = new int[nums1.length];
        for (int i = 0; i < nums1.length; i++) {
            answer[i] = nextGreater.getOrDefault(nums1[i], -1);
        }
        return answer;
    }
}
