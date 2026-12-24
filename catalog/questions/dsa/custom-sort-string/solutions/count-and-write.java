class Solution {
    public String customSortString(String order, String s) {
        boolean[] inOrder = new boolean[26];
        for (char ch : order.toCharArray()) inOrder[ch - 'a'] = true;
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        StringBuilder out = new StringBuilder();
        for (char ch : order.toCharArray()) {
            String block = String.valueOf(ch).repeat(counts[ch - 'a']); // empty when s has no copy of ch
            out.append(block);
        }
        // The last block holds every letter that order never mentions.
        StringBuilder block = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (!inOrder[ch - 'a']) block.append(ch);
        }
        out.append(block);
        return out.toString();
    }
}
