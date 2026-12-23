class Solution {
    public int[] nextGreaterElement(int[] nums1, int[] nums2) {
        int[] answer = new int[nums1.length];
        Map<Integer, Integer> nextGreater = new HashMap<>();
        Deque<Integer> waiting = new ArrayDeque<>(); // values still looking for a larger one, largest at the bottom
        for (int value : nums2) {
            while (!waiting.isEmpty() && waiting.peek() < value) {
                int smaller = waiting.pop();
                nextGreater.put(smaller, value);
            }
            waiting.push(value);
        }
        for (int i = 0; i < nums1.length; i++) {
            int asked = nums1[i];
            int found = nextGreater.getOrDefault(asked, -1);
            answer[i] = found;
        }
        return answer;
    }
}
