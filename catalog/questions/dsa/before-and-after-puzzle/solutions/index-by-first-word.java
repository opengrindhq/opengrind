class Solution {
    public List<String> beforeAndAfter(String[] phrases) {
        int n = phrases.length;
        String[][] words = new String[n][];
        Map<String, List<Integer>> byFirst = new HashMap<>();
        for (int i = 0; i < n; i++) {
            words[i] = phrases[i].split(" ");
            byFirst.computeIfAbsent(words[i][0], k -> new ArrayList<>()).add(i);
        }
        TreeSet<String> merged = new TreeSet<>();
        for (int i = 0; i < n; i++) {
            String last = words[i][words[i].length - 1];
            List<Integer> partners = byFirst.getOrDefault(last, List.of());
            for (int j : partners) {
                if (j == i) continue;
                List<String> parts = new ArrayList<>(Arrays.asList(words[i]));
                parts.addAll(Arrays.asList(words[j]).subList(1, words[j].length));
                merged.add(String.join(" ", parts));
            }
        }
        return new ArrayList<>(merged);
    }
}
