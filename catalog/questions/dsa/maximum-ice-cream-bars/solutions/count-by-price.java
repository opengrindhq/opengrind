class Solution {
    public int maxIceCream(int[] costs, int coins) {
        int highest = 0;
        for (int price : costs) highest = Math.max(highest, price);
        int[] counts = new int[highest + 1];
        for (int price : costs) counts[price]++;
        int bought = 0;
        for (int price = 1; price <= highest; price++) {
            int most = coins / price; // how many bars the coins cover at this price
            int affordable = Math.min(counts[price], most);
            int spend = affordable * price;
            bought += affordable;
            coins -= spend;
            if (affordable < counts[price]) break; // the coins left are below this price
        }
        return bought;
    }
}
