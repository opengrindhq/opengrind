class Solution {
    public String sumPalindromes(int n) {
        int half = (n + 1) / 2;
        int lowest = n == 1 ? 0 : 1;
        long combos = 10 - lowest;
        for (int k = 1; k < half; k++) combos *= 10;
        long total = 0;
        for (int i = 0; i < half; i++) {
            long perDigit = i == 0 ? combos / (10 - lowest) : combos / 10;
            int j = n - 1 - i;
            long weight = i == j ? tenPow(j) : tenPow(j) + tenPow(i);
            total += 45 * perDigit * weight;
        }
        return String.valueOf(total);
    }

    private long tenPow(int e) {
        long r = 1;
        for (int k = 0; k < e; k++) r *= 10;
        return r;
    }
}
