class Solution {
    public String firstDuplicateWithin(int[] ids, int[] times) {
        Map<Integer, Integer> last = new HashMap<>();
        for (int i = 0; i < ids.length; i++) {
            Integer prev = last.get(ids[i]);
            if (prev != null && times[i] - prev <= 10) {
                return String.valueOf(ids[i]);
            }
            last.put(ids[i], times[i]);
        }
        return "NONE";
    }
}
