class Solution {
    public int[] minOperations(String boxes) {
        int n = boxes.length();
        int total = 0;
        int startCost = 0;
        for (int i = 0; i < n; i++) {
            if (boxes.charAt(i) == '1') {
                total++;
                startCost += i;
            }
        }
        int[] answer = new int[n];
        answer[0] = startCost;
        int left = 0;
        for (int i = 1; i < n; i++) {
            if (boxes.charAt(i - 1) == '1') left++;
            int right = total - left;
            answer[i] = answer[i - 1] + left - right;
        }
        return answer;
    }
}
