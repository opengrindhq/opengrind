class Solution {
    public int maxDifferingPositions(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        int top = 0;
        for (int c : counts) {
            top = Math.max(top, c);
        }
        int n = s.length();
        int others = n - top;
        int forced = Math.max(0, top - others);
        return n - forced;
    }
}
