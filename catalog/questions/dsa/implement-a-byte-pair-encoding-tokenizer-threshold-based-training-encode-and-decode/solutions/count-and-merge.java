class Solution {
    public int[] bpeEncode(String text, int threshold) {
        TreeSet<Character> distinct = new TreeSet<>();
        for (char c : text.toCharArray()) distinct.add(c);
        Map<Character, Integer> ids = new HashMap<>();
        for (char c : distinct) ids.put(c, ids.size());
        List<Integer> tokens = new ArrayList<>();
        for (char c : text.toCharArray()) tokens.add(ids.get(c));
        int largestId = distinct.size() - 1;
        while (true) {
            Map<Long, Integer> counts = new HashMap<>();
            Map<Long, Integer> first = new HashMap<>();
            for (int start = 0; start + 1 < tokens.size(); start++) {
                int x = tokens.get(start);
                int y = tokens.get(start + 1);
                long pair = (long) x * 1_000_000L + y;
                counts.merge(pair, 1, Integer::sum);
                first.putIfAbsent(pair, start);
            }
            if (counts.isEmpty()) break;
            int best = Collections.max(counts.values());
            if (best < threshold) break;
            long bestPair = -1;
            int bestFirst = Integer.MAX_VALUE;
            for (Map.Entry<Long, Integer> e : counts.entrySet()) {
                if (e.getValue() == best && first.get(e.getKey()) < bestFirst) {
                    bestFirst = first.get(e.getKey());
                    bestPair = e.getKey();
                }
            }
            int a = (int) (bestPair / 1_000_000L);
            int b = (int) (bestPair % 1_000_000L);
            largestId++;
            List<Integer> merged = new ArrayList<>();
            int i = 0;
            while (i < tokens.size()) {
                if (i + 1 < tokens.size() && tokens.get(i) == a && tokens.get(i + 1) == b) {
                    merged.add(largestId);
                    i += 2;
                } else {
                    merged.add(tokens.get(i));
                    i++;
                }
            }
            tokens = merged;
        }
        int[] out = new int[tokens.size()];
        for (int j = 0; j < out.length; j++) out[j] = tokens.get(j);
        return out;
    }
}
