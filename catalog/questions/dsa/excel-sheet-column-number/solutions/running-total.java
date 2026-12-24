class Solution {
    public int titleToNumber(String columnTitle) {
        long total = 0;
        for (int i = 0; i < columnTitle.length(); i++) {
            char ch = columnTitle.charAt(i);
            int value = ch - 'A' + 1; // A is 1, Z is 26
            long before = total * 26; // the columns in the full rows of 26 above this one
            total = before + value;
        }
        return (int) total;
    }
}
