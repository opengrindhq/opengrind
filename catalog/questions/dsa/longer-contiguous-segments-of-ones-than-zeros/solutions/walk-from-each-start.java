class Solution {
    public boolean checkZeroOnes(String s) {
        int[] longest = new int[2];
        for (int start = 0; start < s.length(); start++) {
            int end = start;
            while (end < s.length() && s.charAt(end) == s.charAt(start)) {
                end++;
            }
            int length = end - start;
            int k = s.charAt(start) - '0';
            longest[k] = Math.max(longest[k], length);
        }
        return longest[1] > longest[0];
    }
}
