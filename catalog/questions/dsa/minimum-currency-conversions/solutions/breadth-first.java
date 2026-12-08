class Solution {
    public int minConversions(String[] fromCodes, String[] toCodes, String source, String target) {
        if (source.equals(target)) return 0;
        Map<String, List<String>> graph = new HashMap<>();
        for (int i = 0; i < fromCodes.length; i++) {
            graph.computeIfAbsent(fromCodes[i], k -> new ArrayList<>()).add(toCodes[i]);
        }
        Map<String, Integer> dist = new HashMap<>();
        dist.put(source, 0);
        Deque<String> queue = new ArrayDeque<>();
        queue.add(source);
        while (!queue.isEmpty()) {
            String cur = queue.poll();
            for (String nxt : graph.getOrDefault(cur, Collections.emptyList())) {
                if (!dist.containsKey(nxt)) {
                    dist.put(nxt, dist.get(cur) + 1);
                    if (nxt.equals(target)) return dist.get(nxt);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
