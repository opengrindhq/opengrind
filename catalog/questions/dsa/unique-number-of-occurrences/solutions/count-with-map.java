class Solution {
    public boolean uniqueOccurrences(int[] arr) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : arr) {
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
        }
        Set<Integer> distinct = new HashSet<>();
        for (int tally : counts.values()) {
            distinct.add(tally);  // a set keeps one copy, so an equal count adds nothing
        }
        return distinct.size() == counts.size();
    }
}
