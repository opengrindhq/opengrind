class Solution {
    public List<String> synonymousSentences(String[] pairs, String[] sentence) {
        Map<String, Set<String>> syn = new HashMap<>();
        for (int i = 0; i + 1 < pairs.length; i += 2) {
            syn.computeIfAbsent(pairs[i], k -> new HashSet<>()).add(pairs[i + 1]);
            syn.computeIfAbsent(pairs[i + 1], k -> new HashSet<>()).add(pairs[i]);
        }
        List<String> partial = new ArrayList<>();
        partial.add("");
        for (String w : sentence) {
            Set<String> options = new LinkedHashSet<>();
            options.add(w);
            options.addAll(syn.getOrDefault(w, Collections.emptySet()));
            List<String> next = new ArrayList<>();
            for (String prefix : partial)
                for (String opt : options)
                    next.add(prefix.isEmpty() ? opt : prefix + " " + opt);
            partial = next;
        }
        return new ArrayList<>(new TreeSet<>(partial));
    }
}
