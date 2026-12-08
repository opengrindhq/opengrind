class Solution {
    public String findValidPair(String s) {
        int[] counts = new int[10];
        for (char c : s.toCharArray()) counts[c - '0']++;
        for (int i = 0; i + 1 < s.length(); i++) {
            int a = s.charAt(i) - '0', b = s.charAt(i + 1) - '0';
            if (a != b && counts[a] == a && counts[b] == b) return s.substring(i, i + 2);
        }
        return "";
    }
}
