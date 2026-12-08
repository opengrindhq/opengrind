class Solution {
    public int[] bpeEncode(String text, int threshold) {
        TreeSet<Character> distinct = new TreeSet<>();
        for (char c : text.toCharArray()) distinct.add(c);
        Map<Character, Integer> ids = new HashMap<>();
        for (char c : distinct) ids.put(c, ids.size());
        List<Integer> tokens = new ArrayList<>();
        for (char c : text.toCharArray()) tokens.add(ids.get(c));
        int nextId = distinct.size();
        while (true) {
            Map<Long, Integer> counts = new HashMap<>();
            Map<Long, Integer> first = new HashMap<>();
            for (int i = 0; i + 1 < tokens.size(); i++) {
                int x = tokens.get(i);
                int y = tokens.get(i + 1);
                long key = (long) x * 1_000_000L + y;
                counts.merge(key, 1, Integer::sum);
                first.putIfAbsent(key, i);
            }
            if (counts.isEmpty()) break;
            int best = Collections.max(counts.values());
            if (best < threshold) break;
            long bestKey = -1;
            int bestFirst = Integer.MAX_VALUE;
            for (Map.Entry<Long, Integer> e : counts.entrySet()) {
                if (e.getValue() == best && first.get(e.getKey()) < bestFirst) {
                    bestFirst = first.get(e.getKey());
                    bestKey = e.getKey();
                }
            }
            int a = (int) (bestKey / 1_000_000L);
            int b = (int) (bestKey % 1_000_000L);
            List<Integer> merged = new ArrayList<>();
            int i = 0;
            while (i < tokens.size()) {
                if (i + 1 < tokens.size() && tokens.get(i) == a && tokens.get(i + 1) == b) {
                    merged.add(nextId);
                    i += 2;
                } else {
                    merged.add(tokens.get(i));
                    i++;
                }
            }
            tokens = merged;
            nextId++;
        }
        int[] out = new int[tokens.size()];
        for (int j = 0; j < out.length; j++) out[j] = tokens.get(j);
        return out;
    }
}
