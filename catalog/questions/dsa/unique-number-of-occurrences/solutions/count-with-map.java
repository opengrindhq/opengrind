class Solution {
    public boolean uniqueOccurrences(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : arr) {
            counts.merge(value, 1, Integer::sum);
        }
        Set<Integer> distinct = new HashSet<>(counts.values());
        return distinct.size() == counts.size();
    }
}
