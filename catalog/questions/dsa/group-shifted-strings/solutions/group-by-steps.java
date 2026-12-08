class Solution {
    public List<List<String>> groupShifted(String[] strings) {
        Map<String, List<String>> groups = new LinkedHashMap<>();
        for (String word : strings) {
            StringBuilder key = new StringBuilder();
            for (int i = 0; i < word.length(); i++) {
                key.append((word.charAt(i) - word.charAt(0) + 26) % 26).append(',');
            }
            groups.computeIfAbsent(key.toString(), k -> new ArrayList<>()).add(word);
        }
        return new ArrayList<>(groups.values());
    }
}
