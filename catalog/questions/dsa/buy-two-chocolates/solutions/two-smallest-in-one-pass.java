class Solution {
    public int buyChoco(int[] prices, int money) {
        int first = Integer.MAX_VALUE, second = Integer.MAX_VALUE;
        for (int p : prices) {
            if (p < first) {
                second = first;
                first = p;
            } else if (p < second) {
                second = p;
            }
        }
        int cost = first + second;
        return cost <= money ? money - cost : money;
    }
}
