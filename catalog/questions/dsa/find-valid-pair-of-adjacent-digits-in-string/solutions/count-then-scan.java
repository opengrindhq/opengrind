class Solution {
    public String findValidPair(String s) {
        int[] counts = new int[10];  // counts[d] is how many times the digit d is in s
        for (char c : s.toCharArray()) {
            int digit = c - '0';
            counts[digit]++;
        }
        for (int i = 0; i + 1 < s.length(); i++) {
            String pair = s.substring(i, i + 2);
            int a = pair.charAt(0) - '0', b = pair.charAt(1) - '0';
            if (a != b && counts[a] == a && counts[b] == b) return pair;
        }
        return "";
    }
}
