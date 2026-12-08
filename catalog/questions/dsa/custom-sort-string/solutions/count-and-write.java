class Solution {
    public String customSortString(String order, String s) {
        int[] counts = new int[26];
        boolean[] inOrder = new boolean[26];
        for (char c : order.toCharArray()) inOrder[c - 'a'] = true;
        for (char c : s.toCharArray()) counts[c - 'a']++;
        StringBuilder out = new StringBuilder();
        for (char c : order.toCharArray()) {
            for (int i = 0; i < counts[c - 'a']; i++) out.append(c);
        }
        for (char c : s.toCharArray()) {
            if (!inOrder[c - 'a']) out.append(c);
        }
        return out.toString();
    }
}
