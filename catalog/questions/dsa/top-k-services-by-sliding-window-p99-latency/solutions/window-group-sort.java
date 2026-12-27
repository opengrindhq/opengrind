class Solution {
    public List<String> topKServices(int[] timestamps, String[] services, int[] latencies, int k) {
        int latest = timestamps[0];
        for (int t : timestamps) latest = Math.max(latest, t);
        int cutoff = latest - 3600;
        Map<String, List<Integer>> groups = new HashMap<>();
        for (int i = 0; i < timestamps.length; i++) {
            if (timestamps[i] > cutoff) {
                groups.computeIfAbsent(services[i], x -> new ArrayList<>()).add(latencies[i]);
            }
        }
        Map<String, Integer> p99 = new HashMap<>();
        for (Map.Entry<String, List<Integer>> entry : groups.entrySet()) {
            List<Integer> values = entry.getValue();
            Collections.sort(values);
            int rank = (99 * values.size() + 99) / 100;
            p99.put(entry.getKey(), values.get(rank - 1));
        }
        List<String> names = new ArrayList<>(p99.keySet());
        names.sort((a, b) -> {
            int pa = p99.get(a), pb = p99.get(b);
            return pa != pb ? pb - pa : a.compareTo(b);
        });
        List<String> top = new ArrayList<>(names.subList(0, Math.min(k, names.size())));
        return top;
    }
}
