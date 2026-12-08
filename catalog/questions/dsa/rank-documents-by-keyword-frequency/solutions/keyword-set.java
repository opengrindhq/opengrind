class Solution {
    public int[] rankDocuments(String[] documents, String[] keywords) {
        Set<String> wanted = new HashSet<>(Arrays.asList(keywords));
        int n = documents.length;
        int[] scores = new int[n];
        for (int i = 0; i < n; i++) {
            for (String word : documents[i].split(" ")) {
                if (wanted.contains(word)) scores[i]++;
            }
        }
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        final int[] s = scores;
        Arrays.sort(order, (a, b) -> s[a] != s[b] ? s[b] - s[a] : a - b);
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = order[i];
        return result;
    }
}
