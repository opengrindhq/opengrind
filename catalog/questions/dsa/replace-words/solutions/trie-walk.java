class Solution {
    public String replaceWords(String[] dictionary, String sentence) {
        int[][] child = new int[100001][26];
        boolean[] rootEnd = new boolean[100001];
        int nodes = 1;
        for (String root : dictionary) {
            int node = 0;
            for (int i = 0; i < root.length(); i++) {
                int idx = root.charAt(i) - 'a';
                if (child[node][idx] == 0) child[node][idx] = nodes++;
                node = child[node][idx];
            }
            rootEnd[node] = true;
        }

        StringBuilder result = new StringBuilder();
        String[] words = sentence.split(" ");
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            String replacement = word;
            int node = 0;
            for (int i = 0; i < word.length(); i++) {
                int next = child[node][word.charAt(i) - 'a'];
                if (next == 0) break;
                node = next;
                if (rootEnd[node]) {
                    replacement = word.substring(0, i + 1);
                    break;
                }
            }
            if (w > 0) result.append(' ');
            result.append(replacement);
        }
        return result.toString();
    }
}
