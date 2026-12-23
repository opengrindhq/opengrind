class Solution {
    public int countOccurrences(String text, String pattern) {
        int n = text.length(), m = pattern.length();
        int count = 0;
        for (int start = 0; start + m <= n; start++) {
            int k = 0;
            while (k < m && text.charAt(start + k) == pattern.charAt(k)) k++;
            if (k == m) count++;
        }
        return count;
    }
}
