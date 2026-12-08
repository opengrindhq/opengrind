class Solution {
    public int maxDifferingPositions(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) {
            counts[ch - 'a']++;
        }
        int top = 0;
        for (int c : counts) {
            top = Math.max(top, c);
        }
        int n = s.length();
        return n - Math.max(0, 2 * top - n);
    }
}
