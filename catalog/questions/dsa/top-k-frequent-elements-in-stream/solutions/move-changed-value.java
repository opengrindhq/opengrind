class Solution {
    public List<List<Integer>> topKStream(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        List<Integer> top = new ArrayList<>();
        List<List<Integer>> out = new ArrayList<>();
        for (int x : nums) {
            int count = counts.merge(x, 1, Integer::sum);
            // Only x changed. Lift it out: the numbers left are still in the right order.
            top.remove(Integer.valueOf(x));
            int pos = 0;
            while (pos < top.size()) {
                int other = top.get(pos);
                int otherCount = counts.get(other);
                if (otherCount > count || (otherCount == count && other < x)) {
                    pos++; // other still ranks ahead of x
                } else {
                    break;
                }
            }
            top.add(pos, x);
            while (top.size() > k) {
                top.remove(top.size() - 1);
            }
            out.add(new ArrayList<>(top));
        }
        return out;
    }
}
