class Solution {
    public List<List<String>> countByFrequency(String[] names) {
        Set<String> distinct = new LinkedHashSet<>(Arrays.asList(names));  // each name once
        TreeMap<Integer, List<String>> groups = new TreeMap<>();  // keeps the counts in order
        for (String name : distinct) {
            int count = 0;
            for (String other : names) {
                if (other.equals(name)) count++;
            }
            groups.computeIfAbsent(count, k -> new ArrayList<>()).add(name);
        }
        List<List<String>> result = new ArrayList<>();
        for (List<String> group : groups.values()) {
            Collections.sort(group);
            result.add(group);
        }
        return result;
    }
}
