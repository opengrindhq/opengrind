class AutocompleteSystem {
    private final Map<String, Integer> counts = new HashMap<>();
    private String typed = "";

    public AutocompleteSystem(String[] sentences, int[] times) {
        for (int i = 0; i < sentences.length; i++) counts.put(sentences[i], times[i]);
    }

    public List<String> input(char c) {
        if (c == '#') {
            counts.merge(typed, 1, Integer::sum);
            typed = "";
            return new ArrayList<>();
        }
        typed += c;
        List<String> matches = new ArrayList<>();
        for (String s : counts.keySet()) {
            if (s.startsWith(typed)) matches.add(s);
        }
        matches.sort((a, b) -> {
            int byCount = counts.get(b).compareTo(counts.get(a));
            return byCount != 0 ? byCount : a.compareTo(b);
        });
        return new ArrayList<>(matches.subList(0, Math.min(3, matches.size())));
    }
}
