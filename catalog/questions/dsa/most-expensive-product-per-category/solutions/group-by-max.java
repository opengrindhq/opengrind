class Solution {
    public String[][] mostExpensivePerCategory(String[] categories, String[] names, int[] prices) {
        Map<String, Integer> best = new LinkedHashMap<>();
        for (int i = 0; i < categories.length; i++) {
            Integer b = best.get(categories[i]);
            if (b == null || prices[i] > prices[b]) {
                best.put(categories[i], i);
            }
        }
        String[][] out = new String[best.size()][];
        int r = 0;
        for (int i : best.values()) {
            out[r++] = new String[] {categories[i], names[i], String.valueOf(prices[i])};
        }
        return out;
    }
}
