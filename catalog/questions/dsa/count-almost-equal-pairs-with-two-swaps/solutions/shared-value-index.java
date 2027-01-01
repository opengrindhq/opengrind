class Solution {
    public int countAlmostEqualPairs(int[] nums) {
        int width = Integer.toString(Arrays.stream(nums).max().getAsInt()).length();
        Map<Integer, Integer> seen = new HashMap<>();
        Map<Integer, Set<Integer>> holders = new HashMap<>();
        long count = 0;
        for (int x : nums) {
            Set<Integer> reachable = reach(x, width);
            Set<Integer> earlier = new HashSet<>();
            for (int z : reachable) {
                if (holders.containsKey(z)) earlier.addAll(holders.get(z));
            }
            long found = 0;
            for (int v : earlier) found += seen.get(v);
            count += found;
            seen.merge(x, 1, Integer::sum);
            for (int z : reachable) holders.computeIfAbsent(z, key -> new HashSet<>()).add(x);
        }
        return (int) count;
    }

    private static Set<Integer> reach(int x, int width) {
        String digits = Integer.toString(x);
        digits = "0".repeat(width - digits.length()) + digits;
        Set<Integer> values = new HashSet<>();
        values.add(x);
        for (int a = 0; a < digits.length(); a++) {
            for (int b = a + 1; b < digits.length(); b++) {
                char[] swapped = digits.toCharArray();
                char tmp = swapped[a];
                swapped[a] = swapped[b];
                swapped[b] = tmp;
                values.add(Integer.parseInt(new String(swapped)));
            }
        }
        return values;
    }
}
