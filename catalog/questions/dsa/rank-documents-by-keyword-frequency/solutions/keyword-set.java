class Solution {
    public int[] rankDocuments(String[] documents, String[] keywords) {
        Set<String> wanted = new HashSet<>(Arrays.asList(keywords));
        int n = documents.length;
        int[] scores = new int[n];
        for (int i = 0; i < n; i++) {
            String[] words = documents[i].split(" ");
            for (String word : words) {
                if (wanted.contains(word)) scores[i]++;
            }
        }
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        // highest score first, lowest index first on ties
        Arrays.sort(order, (a, b) -> scores[a] != scores[b] ? scores[b] - scores[a] : a - b);
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = order[i];
        return result;
    }
}
