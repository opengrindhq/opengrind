class Solution {
    public int titleToNumber(String columnTitle) {
        long total = 0;
        int n = columnTitle.length();
        for (int i = 0; i < n; i++) {
            char ch = columnTitle.charAt(i);
            int value = ch - 'A' + 1; // A is 1, Z is 26
            long place = 1; // 1 for the last letter, 26 times more for each place to its left
            for (int k = 0; k < n - 1 - i; k++) {
                place *= 26;
            }
            long part = value * place;
            total += part;
        }
        return (int) total;
    }
}
