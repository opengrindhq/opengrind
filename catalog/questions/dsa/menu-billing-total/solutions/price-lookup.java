class Solution {
    public int menuBillingTotal(String[] codes, String[] names, int[] prices, String[] order) {
        Map<String, Integer> priceOf = new HashMap<>();
        for (int i = 0; i < codes.length; i++) priceOf.put(codes[i], prices[i]);
        int total = 0;
        for (String code : order) total += priceOf.get(code);
        if (total < 300) total += 50;
        return total;
    }
}
