class Solution {
    public String multisetCheck(String a, String b, String c) {
        int[] counts = new int[26];
        String all = a + b;
        for (int i = 0; i < all.length(); i++) {
            counts[all.charAt(i) - 'A']++;
        }
        for (int i = 0; i < c.length(); i++) {
            counts[c.charAt(i) - 'A']--;
        }
        for (int i = 0; i < counts.length; i++) {
            if (counts[i] != 0) {
                return "NO";
            }
        }
        return "YES";
    }
}
