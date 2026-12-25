class Solution {
    public int[] finalPrices(int[] prices) {
        int[] answer = prices.clone();
        Deque<Integer> waiting = new ArrayDeque<>();
        for (int j = 0; j < prices.length; j++) {
            int price = prices[j];
            while (!waiting.isEmpty() && prices[waiting.peek()] >= price) {
                int i = waiting.pop();
                int pay = prices[i] - price;
                answer[i] = pay;
            }
            waiting.push(j);
        }
        return answer;
    }
}
