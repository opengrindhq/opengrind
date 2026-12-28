class Solution {
    public String smallestStable(String digits, int k) {
        int n = digits.length();
        char[] prefix = digits.substring(0, k).toCharArray();
        char[] repeated = new char[n];
        for (int i = 0; i < n; i++) repeated[i] = prefix[i % k];
        // The first position where the two strings differ decides which is larger.
        int at = 0;
        while (at < n && repeated[at] == digits.charAt(at)) at++;
        boolean smaller = at < n && repeated[at] < digits.charAt(at);
        if (!smaller) return new String(repeated);
        // Add one to the prefix: each 9 at its end turns into 0 and carries to the left.
        int j = k - 1;
        while (prefix[j] == '9') {
            prefix[j] = '0';
            j--;
        }
        prefix[j]++;
        for (int i = 0; i < n; i++) repeated[i] = prefix[i % k];
        return new String(repeated);
    }
}
