class Solution {
    public int[] sumPrefixScores(String[] words) {
        Map<String, Integer> counts = new HashMap<>();
        for (String word : words) {
            for (int length = 1; length <= word.length(); length++) {
                String prefix = word.substring(0, length);
                counts.merge(prefix, 1, Integer::sum);
            }
        }
        int[] answer = new int[words.length];
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            int total = 0;
            for (int length = 1; length <= word.length(); length++) {
                String prefix = word.substring(0, length);
                total += counts.get(prefix);
            }
            answer[w] = total;
        }
        return answer;
    }
}
