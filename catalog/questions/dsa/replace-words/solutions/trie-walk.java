class Solution {
    public String replaceWords(String[] dictionary, String sentence) {
        // At most one node for each letter of the roots, and one for the top.
        int maxNodes = 1;
        for (String root : dictionary) maxNodes += root.length();

        // trie[node] holds the 26 children of a node, 0 where there is none. rootEnd marks where a root ends.
        int[][] trie = new int[maxNodes][26];
        boolean[] rootEnd = new boolean[maxNodes];
        int nodes = 1;
        for (String root : dictionary) {
            int node = 0;
            for (int i = 0; i < root.length(); i++) {
                int ch = root.charAt(i) - 'a';
                boolean isNew = trie[node][ch] == 0;
                if (isNew) trie[node][ch] = nodes++;
                node = trie[node][ch];
            }
            rootEnd[node] = true;
        }

        String[] words = sentence.split(" ");
        StringBuilder out = new StringBuilder();
        for (String word : words) {
            String replacement = word;
            int node = 0;
            for (int i = 0; i < word.length(); i++) {
                int child = trie[node][word.charAt(i) - 'a'];
                if (child == 0) break;
                node = child;
                if (rootEnd[node]) {
                    replacement = word.substring(0, i + 1);
                    break;
                }
            }
            if (out.length() > 0) out.append(' ');
            out.append(replacement);
        }
        return out.toString();
    }
}
