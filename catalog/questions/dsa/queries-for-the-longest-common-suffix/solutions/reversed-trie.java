class Solution {
    public int[] stringIndices(String[] wordsContainer, String[] wordsQuery) {
        int total = 1;
        for (String word : wordsContainer) total += word.length();
        int[] children = new int[total * 26];
        Arrays.fill(children, -1);
        int[] best = new int[total];
        Arrays.fill(best, -1);
        int nodes = 1;
        for (int index = 0; index < wordsContainer.length; index++) {
            String word = wordsContainer[index];
            int node = 0;
            for (int p = -1; p < word.length(); p++) {
                if (p >= 0) {
                    int c = word.charAt(word.length() - 1 - p) - 'a';
                    if (children[node * 26 + c] == -1) children[node * 26 + c] = nodes++;
                    node = children[node * 26 + c];
                }
                // Words arrive in index order, so a tie on length keeps the earlier word.
                if (best[node] == -1 || word.length() < wordsContainer[best[node]].length()) best[node] = index;
            }
        }
        int[] answers = new int[wordsQuery.length];
        for (int q = 0; q < wordsQuery.length; q++) {
            String query = wordsQuery[q];
            int deepest = 0;
            for (int p = query.length() - 1; p >= 0; p--) {
                int child = children[deepest * 26 + (query.charAt(p) - 'a')];
                if (child == -1) break;
                deepest = child;
            }
            answers[q] = best[deepest];
        }
        return answers;
    }
}
