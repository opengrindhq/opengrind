class Solution {
    public int[] rankDocuments(String[] documents, String[] keywords) {
        int n = documents.length;
        int[] scores = new int[n];
        for (int i = 0; i < n; i++) {
            String[] words = documents[i].split(" ");
            for (String keyword : keywords) {
                int found = 0;
                for (String word : words) {  // reads every word of the document
                    if (word.equals(keyword)) found++;
                }
                scores[i] += found;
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
