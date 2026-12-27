class Solution {
    public List<String> mostRecentByDepartment(String[] names, String[] departments, int[] last_seen) {
        Map<String, Integer> best = new LinkedHashMap<>();
        for (int i = 0; i < departments.length; i++) {
            String dept = departments[i];
            Integer holder = best.get(dept);
            if (holder == null || last_seen[i] > last_seen[holder]) {
                best.put(dept, i);
            }
        }
        List<String> result = new ArrayList<>();
        for (int i : best.values()) {
            result.add(names[i]);
        }
        return result;
    }
}
