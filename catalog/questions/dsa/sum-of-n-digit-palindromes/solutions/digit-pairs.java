class Solution {
    public String sumPalindromes(int n) {
        int half = (n + 1) / 2;
        int lowest = n == 1 ? 0 : 1;
        long combos = 10 - lowest;
        for (int k = 1; k < half; k++) combos *= 10;
        long total = 0;
        for (int i = 0; i < half; i++) {
            long perDigit = i == 0 ? combos / (10 - lowest) : combos / 10;
            long digitTotal = 45 * perDigit; // 0 + 1 + ... + 9 = 45
            int j = n - 1 - i;
            long leftPlace = tenPow(j), rightPlace = tenPow(i);
            long weight = i == j ? leftPlace : leftPlace + rightPlace;
            long added = digitTotal * weight;
            total += added;
        }
        return String.valueOf(total);
    }

    private long tenPow(int e) {
        long r = 1;
        for (int k = 0; k < e; k++) r *= 10;
        return r;
    }
}
