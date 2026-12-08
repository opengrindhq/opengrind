class Solution {
    public int longestPalindrome(String s) {
        int[] counts = new int[128];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i)]++;
        int total = 0;
        boolean hasOdd = false;
        for (int count : counts) {
            total += count - count % 2;
            if (count % 2 == 1) hasOdd = true;
        }
        return hasOdd ? total + 1 : total;
    }
}
