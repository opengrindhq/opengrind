class Solution {
    public List<Integer> minTools(List<List<String>> tools, String source, String target) {
        List<Integer> path = new ArrayList<>();
        if (source.equals(target)) return path;
        Map<String, List<Integer>> holders = new HashMap<>();
        for (int i = 0; i < tools.size(); i++)
            for (String fmt : tools.get(i)) holders.computeIfAbsent(fmt, k -> new ArrayList<>()).add(i);
        // For each format reached: the format before it and the tool that reached it.
        Map<String, String> reached = new HashMap<>();
        Map<String, Integer> via = new HashMap<>();
        Set<String> known = new HashSet<>();
        known.add(source);
        boolean[] used = new boolean[tools.size()];
        Deque<String> queue = new ArrayDeque<>();
        queue.add(source);
        while (!queue.isEmpty()) {
            String cur = queue.poll();
            for (int i : holders.getOrDefault(cur, List.of())) {
                if (used[i]) continue;
                used[i] = true;
                for (String nxt : tools.get(i)) {
                    if (known.add(nxt)) {
                        reached.put(nxt, cur);
                        via.put(nxt, i);
                        queue.add(nxt);
                    }
                }
            }
        }
        String fmt = target;
        while (via.containsKey(fmt)) {
            path.add(via.get(fmt));
            fmt = reached.get(fmt);
        }
        Collections.reverse(path);
        return path;
    }
}
