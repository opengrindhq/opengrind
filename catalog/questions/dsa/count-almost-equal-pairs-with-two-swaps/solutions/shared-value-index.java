class Solution {
    public int countAlmostEqualPairs(int[] nums) {
        Map<Integer, Integer> seen = new HashMap<>();
        Map<Integer, List<Integer>> holders = new HashMap<>();
        long count = 0;
        for (int x : nums) {
            Set<Integer> reachable = reach(x);
            Set<Integer> earlier = new HashSet<>();
            for (int z : reachable) {
                List<Integer> list = holders.get(z);
                if (list != null) earlier.addAll(list);
            }
            for (int v : earlier) count += seen.get(v);
            seen.merge(x, 1, Integer::sum);
            for (int z : reachable) holders.computeIfAbsent(z, key -> new ArrayList<>()).add(x);
        }
        return (int) count;
    }

    private static Set<Integer> reach(int x) {
        String s = Integer.toString(x);
        Set<Integer> out = new HashSet<>();
        out.add(x);
        for (int i = 0; i < s.length(); i++) {
            for (int j = i + 1; j < s.length(); j++) {
                char[] t = s.toCharArray();
                char tmp = t[i];
                t[i] = t[j];
                t[j] = tmp;
                out.add(Integer.parseInt(new String(t)));
            }
        }
        return out;
    }
}
