class Solution {
    public List<List<String>> groupShifted(String[] strings) {
        Map<String, List<String>> groups = new HashMap<>();
        for (String word : strings) {
            int start = word.charAt(0) - 'a';
            StringBuilder steps = new StringBuilder();
            for (char ch : word.toCharArray()) {
                int place = ch - 'a';
                int gap = place - start;
                int step = (gap + 26) % 26; // % keeps the minus sign in Java, so add 26 first
                steps.append(step).append(','); // the comma keeps 1, 11 apart from 11, 1
            }
            String key = steps.toString();
            groups.computeIfAbsent(key, k -> new ArrayList<>()).add(word);
        }
        return new ArrayList<>(groups.values());
    }
}
