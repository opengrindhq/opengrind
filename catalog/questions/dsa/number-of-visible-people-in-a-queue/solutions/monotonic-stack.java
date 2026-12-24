class Solution {
    public int[] canSeePersonsCount(int[] heights) {
        int n = heights.length;
        int[] answer = new int[n];
        Deque<Integer> stack = new ArrayDeque<>();  // heights that can still be seen from further left; the shortest is on top
        for (int i = n - 1; i >= 0; i--) {
            int height = heights[i];
            int seen = 0;
            while (!stack.isEmpty() && stack.peek() < height) {
                stack.pop();  // seen from here, and hidden behind this person from now on
                seen++;
            }
            if (!stack.isEmpty()) seen++;  // the first taller person is seen too, and hides everyone after them
            answer[i] = seen;
            stack.push(height);
        }
        return answer;
    }
}
