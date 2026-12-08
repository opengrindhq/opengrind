class Solution {
    public int maxIceCream(int[] costs, int coins) {
        int highest = 0;
        for (int price : costs) highest = Math.max(highest, price);
        int[] counts = new int[highest + 1];
        for (int price : costs) counts[price]++;
        int bought = 0;
        for (int price = 1; price <= highest; price++) {
            int affordable = Math.min(counts[price], coins / price);
            bought += affordable;
            coins -= affordable * price;
            if (affordable < counts[price]) break;
        }
        return bought;
    }
}
