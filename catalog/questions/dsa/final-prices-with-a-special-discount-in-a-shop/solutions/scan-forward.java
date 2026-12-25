class Solution {
    public int[] finalPrices(int[] prices) {
        int[] answer = new int[prices.length];
        for (int i = 0; i < prices.length; i++) {
            int p = prices[i];
            int discount = 0;
            for (int j = i + 1; j < prices.length; j++) {
                if (prices[j] <= p) {
                    discount = prices[j];
                    break;
                }
            }
            int pay = p - discount;
            answer[i] = pay;
        }
        return answer;
    }
}
