class Solution {
    public int countWords(String[] words1, String[] words2) {
        Map<String, Integer> count1 = new HashMap<>();
        Map<String, Integer> count2 = new HashMap<>();
        for (String w : words1) {
            count1.merge(w, 1, Integer::sum);
        }
        for (String w : words2) {
            count2.merge(w, 1, Integer::sum);
        }
        int total = 0;
        for (Map.Entry<String, Integer> entry : count1.entrySet()) {
            if (entry.getValue() == 1 && count2.getOrDefault(entry.getKey(), 0) == 1) {
                total++;
            }
        }
        return total;
    }
}
