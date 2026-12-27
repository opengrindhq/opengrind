class Solution {
    public String firstDuplicateWithin(int[] ids, int[] times) {
        Map<Integer, Integer> last = new HashMap<>(); // ID -> the time of its latest use so far
        for (int i = 0; i < ids.length; i++) {
            int x = ids[i], t = times[i];
            Integer before = last.get(x);
            if (before != null) {
                int gap = t - before;
                if (gap <= 10) {
                    return String.valueOf(x);
                }
            }
            // Later transactions are closer to t than to any older use of x.
            last.put(x, t);
        }
        return "NONE";
    }
}
