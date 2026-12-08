class Solution {
    public String convertToTitle(int columnNumber) {
        StringBuilder letters = new StringBuilder();
        long n = columnNumber;
        while (n > 0) {
            n -= 1;
            letters.append((char) ('A' + n % 26));
            n /= 26;
        }
        return letters.reverse().toString();
    }
}
