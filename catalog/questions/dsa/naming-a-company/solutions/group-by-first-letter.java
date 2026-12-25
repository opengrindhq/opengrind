class Solution {
    public long distinctNames(String[] ideas) {
        // Group the ideas by first letter; each group holds the tails (the rest of each word).
        List<Set<String>> groups = new ArrayList<>();
        for (int i = 0; i < 26; i++) {
            groups.add(new HashSet<>());
        }
        for (String word : ideas) {
            groups.get(word.charAt(0) - 'a').add(word.substring(1));
        }
        long total = 0;
        for (int a = 0; a < 26; a++) {
            for (int b = 0; b < 26; b++) {
                Set<String> ga = groups.get(a);
                Set<String> gb = groups.get(b);
                if (a == b || ga.isEmpty() || gb.isEmpty()) {
                    continue;
                }
                // A tail in both groups turns its word into a listed word, so it is not free.
                long shared = 0;
                for (String tail : ga) {
                    if (gb.contains(tail)) {
                        shared++;
                    }
                }
                long freeA = ga.size() - shared;
                long freeB = gb.size() - shared;
                long count = freeA * freeB;
                total += count;
            }
        }
        return total;
    }
}
