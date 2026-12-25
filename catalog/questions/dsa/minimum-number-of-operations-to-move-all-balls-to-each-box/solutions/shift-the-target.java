class Solution {
    public int[] minOperations(String boxes) {
        int n = boxes.length();
        int total = 0;
        // Cost for box 0: a ball in box j walks j steps.
        int cost = 0;
        for (int j = 0; j < n; j++) {
            if (boxes.charAt(j) == '1') {
                total++;
                cost += j;
            }
        }
        int[] answer = new int[n];
        answer[0] = cost;
        int left = 0; // balls behind the target
        for (int i = 1; i < n; i++) {
            if (boxes.charAt(i - 1) == '1') left++;
            int right = total - left; // balls at box i or ahead of it
            // The target moved from box i - 1 to box i: one more step for each left ball, one fewer for each right ball.
            int change = left - right;
            cost += change;
            answer[i] = cost;
        }
        return answer;
    }
}
