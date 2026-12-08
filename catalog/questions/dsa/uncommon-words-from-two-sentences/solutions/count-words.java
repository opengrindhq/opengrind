class Solution {
    public String[] uncommonFromSentences(String s1, String s2) {
        Map<String, Integer> counts = new HashMap<>();
        for (String word : (s1 + " " + s2).split(" ")) {
            counts.merge(word, 1, Integer::sum);
        }
        List<String> result = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            if (entry.getValue() == 1) result.add(entry.getKey());
        }
        return result.toArray(new String[0]);
    }
}
