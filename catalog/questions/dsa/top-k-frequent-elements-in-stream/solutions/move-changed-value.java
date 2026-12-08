class Solution {
    public List<List<Integer>> topKStream(int[] nums, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        List<Integer> top = new ArrayList<>();
        List<List<Integer>> out = new ArrayList<>();
        for (int x : nums) {
            int c = counts.merge(x, 1, Integer::sum);
            top.remove(Integer.valueOf(x));
            int pos = 0;
            while (pos < top.size()) {
                int t = top.get(pos);
                int ct = counts.get(t);
                if (ct > c || (ct == c && t < x)) {
                    pos++;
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
