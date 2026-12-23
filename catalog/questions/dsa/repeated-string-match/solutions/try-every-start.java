class Solution {
    public int repeatedStringMatch(String a, String b) {
        int n = a.length(), m = b.length();
        for (int start = 0; start < n; start++) {
            int matched = 0;
            while (matched < m && b.charAt(matched) == a.charAt((start + matched) % n)) matched++;
            if (matched == m) {
                int copies = (start + m + n - 1) / n;
                return copies;
            }
        }
        return -1;
    }
}
