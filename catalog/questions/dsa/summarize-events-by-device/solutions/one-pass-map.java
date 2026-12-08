class Solution {
    public List<String> summarizeEvents(String[] deviceIds, int[] timestamps) {
        Map<String, Integer> latest = new HashMap<>();
        Map<String, Integer> count = new HashMap<>();
        for (int i = 0; i < deviceIds.length; i++) {
            String d = deviceIds[i];
            int t = timestamps[i];
            count.merge(d, 1, Integer::sum);
            if (!latest.containsKey(d) || t > latest.get(d)) {
                latest.put(d, t);
            }
        }
        List<String> out = new ArrayList<>();
        for (String d : latest.keySet()) {
            out.add(d + " " + latest.get(d) + " " + count.get(d));
        }
        return out;
    }
}
