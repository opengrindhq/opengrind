class Solution {
    public String intToRoman(int num) {
        // Each pair is an entry of its own, so four of one symbol are never needed.
        int[] values = {1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1};
        String[] symbols = {"M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"};
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < values.length; i++) {
            int value = values[i];
            String symbol = symbols[i];
            while (num >= value) {
                out.append(symbol);
                num -= value;
            }
        }
        return out.toString();
    }
}
