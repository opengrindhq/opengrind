class Solution {
    public List<String> beforeAndAfter(String[] phrases) {
        int n = phrases.length;
        String[][] words = new String[n][];
        Map<String, List<Integer>> byFirst = new HashMap<>();
        for (int j = 0; j < n; j++) {
            words[j] = phrases[j].split(" ");
            byFirst.computeIfAbsent(words[j][0], k -> new ArrayList<>()).add(j);
        }
        TreeSet<String> merged = new TreeSet<>();
        for (int i = 0; i < n; i++) {
            String[] wi = words[i];
            for (int j : byFirst.getOrDefault(wi[wi.length - 1], List.of())) {
                if (j == i) continue;
                List<String> parts = new ArrayList<>(Arrays.asList(wi));
                parts.addAll(Arrays.asList(words[j]).subList(1, words[j].length));
                merged.add(String.join(" ", parts));
            }
        }
        return new ArrayList<>(merged);
    }
}
