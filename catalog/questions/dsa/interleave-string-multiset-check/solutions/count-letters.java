class Solution {
    public String multisetCheck(String a, String b, String c) {
        int[] counts = new int[26]; // one count for each letter, A to Z
        String all = a + b;
        for (int i = 0; i < all.length(); i++) {
            int slot = all.charAt(i) - 'A';
            counts[slot]++; // c must use one more of this letter
        }
        for (int i = 0; i < c.length(); i++) {
            int slot = c.charAt(i) - 'A';
            counts[slot]--; // c uses one of this letter
        }
        for (int i = 0; i < counts.length; i++) {
            if (counts[i] != 0) {
                return "NO";
            }
        }
        return "YES";
    }
}
