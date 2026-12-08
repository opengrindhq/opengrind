class Solution {
    public int[] sumPrefixScores(String[] words) {
        int total = 0;
        for (String w : words) {
            total += w.length();
        }
        // Node 0 is the root. next[node][letter] is the child, or -1; count[node] is the words through it.
        int[][] next = new int[total + 1][26];
        for (int[] row : next) {
            Arrays.fill(row, -1);
        }
        int[] count = new int[total + 1];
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
            int node = 0, sum = 0;
            for (int i = 0; i < words[w].length(); i++) {
                node = next[node][words[w].charAt(i) - 'a'];
                sum += count[node];
            }
            answer[w] = sum;
        }
        return answer;
    }
}
