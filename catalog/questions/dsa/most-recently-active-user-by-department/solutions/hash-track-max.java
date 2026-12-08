class Solution {
    public List<String> mostRecentByDepartment(String[] names, String[] departments, int[] last_seen) {
        Map<String, Integer> best = new LinkedHashMap<>();
        for (int i = 0; i < departments.length; i++) {
            Integer cur = best.get(departments[i]);
            if (cur == null || last_seen[i] > last_seen[cur]) {
                best.put(departments[i], i);
            }
        }
        List<String> result = new ArrayList<>();
        for (int i : best.values()) {
            result.add(names[i]);
        }
        return result;
    }
}
