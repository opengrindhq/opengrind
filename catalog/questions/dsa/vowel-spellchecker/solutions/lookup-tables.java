class Solution {
    public List<String> spellchecker(String[] wordlist, String[] queries) {
        Set<String> exact = new HashSet<>(Arrays.asList(wordlist));
        Map<String, String> byCase = new HashMap<>();
        Map<String, String> byVowels = new HashMap<>();
        for (String word : wordlist) {
            String lower = word.toLowerCase();
            byCase.putIfAbsent(lower, word);
            byVowels.putIfAbsent(shape(lower), word);
        }
        List<String> answer = new ArrayList<>();
        for (String query : queries) {
            String lower = query.toLowerCase();
            if (exact.contains(query)) {
                answer.add(query);
            } else if (byCase.containsKey(lower)) {
                answer.add(byCase.get(lower));
            } else {
                answer.add(byVowels.getOrDefault(shape(lower), ""));
            }
        }
        return answer;
    }

    private String shape(String lower) {
        StringBuilder sb = new StringBuilder();
        for (char c : lower.toCharArray()) {
            sb.append("aeiou".indexOf(c) >= 0 ? '*' : c);
        }
        return sb.toString();
    }
}
