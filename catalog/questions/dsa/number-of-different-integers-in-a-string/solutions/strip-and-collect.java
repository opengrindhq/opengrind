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
                // Keep the last 0 when the run is all zeros.
                while (k < digits.length() - 1 && digits.charAt(k) == '0') {
                    k++;
                }
                seen.add(digits.substring(k));
                i = j;
            } else {
                i++;
            }
        }
        return seen.size();
    }
}
