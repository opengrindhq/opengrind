class Solution {
    public List<String> shiftTimeline(String[] names, int[] starts, int[] ends) {
        TreeMap<Integer, Map<String, Integer>> changes = new TreeMap<>();
        for (int i = 0; i < names.length; i++) {
            changes.computeIfAbsent(starts[i], k -> new HashMap<>()).merge(names[i], 1, Integer::sum);
            changes.computeIfAbsent(ends[i], k -> new HashMap<>()).merge(names[i], -1, Integer::sum);
        }
        List<Integer> times = new ArrayList<>(changes.keySet());
        TreeMap<String, Integer> active = new TreeMap<>();
        List<String> out = new ArrayList<>();
        for (int idx = 0; idx < times.size(); idx++) {
            int t = times.get(idx);
            Map<String, Integer> moves = changes.get(t);
            for (Map.Entry<String, Integer> e : moves.entrySet()) {
                int c = active.getOrDefault(e.getKey(), 0) + e.getValue();
                if (c == 0) active.remove(e.getKey());
                else active.put(e.getKey(), c);
            }
            if (idx + 1 < times.size() && !active.isEmpty()) {
                int nxt = times.get(idx + 1);
                StringBuilder line = new StringBuilder();
                line.append(t).append(' ').append(nxt).append(' ');
                boolean first = true;
                for (Map.Entry<String, Integer> e : active.entrySet()) {
                    for (int c = 0; c < e.getValue(); c++) {
                        if (!first) line.append(',');
                        line.append(e.getKey());
                        first = false;
                    }
                }
                out.add(line.toString());
            }
        }
        return out;
    }
}
