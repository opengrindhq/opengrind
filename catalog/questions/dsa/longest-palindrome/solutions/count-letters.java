class Solution {
    public int longestPalindrome(String s) {
        int[] counts = new int[128];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i)]++;
        int total = 0;
        boolean hasOdd = false;
        for (int letter = 0; letter < 128; letter++) {
            int count = counts[letter];
            int spare = count % 2;  // 1 when one copy is left without a partner
            int used = count - spare;
            total += used;
            if (spare == 1) hasOdd = true;
        }
        return hasOdd ? total + 1 : total;
    }
}
