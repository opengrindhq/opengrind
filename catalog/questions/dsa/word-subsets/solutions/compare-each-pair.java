class Solution {
    public List<String> wordSubsets(String[] words1, String[] words2) {
        List<String> out = new ArrayList<>();
        for (String a : words1) {
            Map<Character, Integer> have = count(a); // letter -> how many copies a has
            boolean ok = true;
            for (String b : words2) {
                for (Map.Entry<Character, Integer> entry : count(b).entrySet()) {
                    char letter = entry.getKey();
                    int asks = entry.getValue();
                    int has = have.getOrDefault(letter, 0);
                    if (has < asks) {
                        ok = false; // b is not a part of a
                        break;
                    }
                }
                if (!ok) break;
            }
            if (ok) out.add(a);
        }
        return out;
    }

    private Map<Character, Integer> count(String word) {
        Map<Character, Integer> counts = new HashMap<>();
        for (int i = 0; i < word.length(); i++) counts.merge(word.charAt(i), 1, Integer::sum);
        return counts;
    }
}
