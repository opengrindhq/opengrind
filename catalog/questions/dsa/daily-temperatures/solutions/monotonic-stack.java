class Solution {
    public int[] dailyTemperatures(int[] temperatures) {
        int n = temperatures.length;
        int[] answer = new int[n];
        Deque<Integer> stack = new ArrayDeque<>();  // days still waiting for a warmer day; the coldest is on top
        for (int i = 0; i < n; i++) {
            int t = temperatures[i];
            while (!stack.isEmpty() && temperatures[stack.peek()] < t) {
                int j = stack.pop();
                int wait = i - j;
                answer[j] = wait;
            }
            stack.push(i);
        }
        return answer;
    }
}
