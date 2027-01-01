class Solution {
    public List<List<String>> countByFrequency(String[] names) {
        Map<String, Integer> counts = new HashMap<>();
        for (String name : names) counts.merge(name, 1, Integer::sum);
        TreeMap<Integer, List<String>> groups = new TreeMap<>();  // keeps the counts in order
        for (Map.Entry<String, Integer> e : counts.entrySet()) {
            groups.computeIfAbsent(e.getValue(), k -> new ArrayList<>()).add(e.getKey());
        }
        List<List<String>> result = new ArrayList<>();
        for (List<String> group : groups.values()) {
            Collections.sort(group);
            result.add(group);
        }
        return result;
    }
}
