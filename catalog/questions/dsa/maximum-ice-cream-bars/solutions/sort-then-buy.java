import java.util.Arrays;

class Solution {
    public int maxIceCream(int[] costs, int coins) {
        int[] prices = costs.clone();
        Arrays.sort(prices);
        int bought = 0;
        for (int price : prices) {
            if (price > coins) break; // every later bar costs at least as much
            coins -= price;
            bought++;
        }
        return bought;
    }
}
