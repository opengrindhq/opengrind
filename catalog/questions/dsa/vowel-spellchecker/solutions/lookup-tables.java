class Solution {
    public List<String> spellchecker(String[] wordlist, String[] queries) {
        Set<String> exact = new HashSet<>(Arrays.asList(wordlist));
        Map<String, String> byCase = new HashMap<>();
        Map<String, String> byVowels = new HashMap<>();
        for (String word : wordlist) {
            String lower = word.toLowerCase();
            String shape = shapeOf(lower);
            if (!byCase.containsKey(lower)) byCase.put(lower, word);
            if (!byVowels.containsKey(shape)) byVowels.put(shape, word);
        }
        List<String> answer = new ArrayList<>();
        for (String query : queries) {
            String queryLower = query.toLowerCase();
            String queryShape = shapeOf(queryLower);
            String pick;
            if (exact.contains(query)) {
                pick = query;
            } else if (byCase.containsKey(queryLower)) {
                pick = byCase.get(queryLower);
            } else {
                pick = byVowels.getOrDefault(queryShape, "");
            }
            answer.add(pick);
        }
        return answer;
    }

    private String shapeOf(String lower) {
        StringBuilder shape = new StringBuilder();
        for (char c : lower.toCharArray()) {
            shape.append("aeiou".indexOf(c) >= 0 ? '*' : c);
        }
        return shape.toString();
    }
}
