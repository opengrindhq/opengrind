class Solution {
    public int titleToNumber(String columnTitle) {
        long total = 0;
        for (int i = 0; i < columnTitle.length(); i++) {
            total = total * 26 + (columnTitle.charAt(i) - 'A' + 1);
        }
        return (int) total;
    }
}
