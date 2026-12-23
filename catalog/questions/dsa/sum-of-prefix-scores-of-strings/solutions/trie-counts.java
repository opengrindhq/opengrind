class Solution {
    public int[] sumPrefixScores(String[] words) {
        int letters = 0;
        for (String word : words) {
            letters += word.length();
        }
        // Node 0 is the root. next[node][letter] is the child, or -1; count[node] is the words through it.
        int[][] next = new int[letters + 1][26];
        for (int[] row : next) {
            Arrays.fill(row, -1);
        }
        int[] count = new int[letters + 1];
        int nodes = 1;
        for (String word : words) {
            int node = 0;
            for (int i = 0; i < word.length(); i++) {
                int idx = word.charAt(i) - 'a';
                if (next[node][idx] == -1) {
                    next[node][idx] = nodes++;
                }
                node = next[node][idx];
                count[node]++;
            }
        }
        int[] answer = new int[words.length];
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            int node = 0, total = 0;
            for (int i = 0; i < word.length(); i++) {
                node = next[node][word.charAt(i) - 'a'];
                total += count[node];
            }
            answer[w] = total;
        }
        return answer;
    }
}
