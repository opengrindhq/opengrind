class Solution {
    public int numDifferentIntegers(String word) {
        Set<String> seen = new HashSet<>();
        int i = 0;
        int n = word.length();
        while (i < n) {
            if (word.charAt(i) >= '0' && word.charAt(i) <= '9') {
                int j = i;
                while (j < n && word.charAt(j) >= '0' && word.charAt(j) <= '9') {
                    j++;
                }
                String digits = word.substring(i, j);
                int k = 0;
                // Drop leading zeros, but never the last digit, so 00 becomes 0.
                while (k < digits.length() - 1 && digits.charAt(k) == '0') {
                    k++;
                }
                String stripped = digits.substring(k);
                seen.add(stripped);
                i = j;
            } else {
                i++;
            }
        }
        return seen.size();
    }
}
