class Solution {
    public boolean areSentencesSimilar(String[] sentence1, String[] sentence2, String[][] similarPairs) {
        if (sentence1.length != sentence2.length) return false;
        Map<String, List<String>> links = new HashMap<>();
        for (String[] pair : similarPairs) {
            links.computeIfAbsent(pair[0], key -> new ArrayList<>()).add(pair[1]);
            links.computeIfAbsent(pair[1], key -> new ArrayList<>()).add(pair[0]);
        }
        for (int i = 0; i < sentence1.length; i++) {
            String a = sentence1[i], b = sentence2[i];
            Set<String> seen = new HashSet<>();  // every position starts its search again
            Deque<String> toFollow = new ArrayDeque<>();
            seen.add(a);
            toFollow.push(a);
            while (!toFollow.isEmpty() && !seen.contains(b)) {
                String word = toFollow.pop();
                for (String near : links.getOrDefault(word, List.of())) {
                    if (seen.add(near)) toFollow.push(near);
                }
            }
            if (!seen.contains(b)) return false;
        }
        return true;
    }
}
