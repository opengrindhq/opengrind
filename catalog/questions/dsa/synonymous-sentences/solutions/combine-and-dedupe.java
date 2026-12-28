class Solution {
    public List<String> synonymousSentences(String[] pairs, String[] sentence) {
        Map<String, Set<String>> syn = new HashMap<>();
        for (int i = 0; i + 1 < pairs.length; i += 2) {
            String a = pairs[i], b = pairs[i + 1];
            syn.computeIfAbsent(a, k -> new HashSet<>()).add(b);
            syn.computeIfAbsent(b, k -> new HashSet<>()).add(a);
        }

        List<String> partial = new ArrayList<>();
        partial.add("");
        for (String w : sentence) {
            // A set, so a repeated pair doesn't multiply the work.
            Set<String> options = new LinkedHashSet<>();
            options.add(w);
            options.addAll(syn.getOrDefault(w, Collections.emptySet()));
            List<String> grown = new ArrayList<>();
            for (String prefix : partial)
                for (String opt : options)
                    grown.add(prefix.isEmpty() ? opt : prefix + " " + opt);
            partial = grown;
        }

        Set<String> answer = new TreeSet<>(partial);
        return new ArrayList<>(answer);
    }
}
