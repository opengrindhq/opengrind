class Solution {
    public int[] finalPrices(int[] prices) {
        int[] answer = prices.clone();
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int j = 0; j < prices.length; j++) {
            while (!waiting.isEmpty() && prices[waiting.peek()] >= prices[j]) {
                int i = waiting.pop();
                answer[i] = prices[i] - prices[j];
            }
            waiting.push(j);
        }
        return answer;
    }
}
