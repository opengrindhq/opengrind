class Solution {
    public int countAlmostEqualPairs(int[] nums) {
        int width = Integer.toString(Arrays.stream(nums).max().getAsInt()).length();
        List<Set<Integer>> reachable = new ArrayList<>();
        for (int x : nums) reachable.add(reach(x, width));
        int count = 0;
        for (int i = 0; i + 1 < nums.length; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                boolean shared = !Collections.disjoint(reachable.get(i), reachable.get(j));
                if (shared) count++;
            }
        }
        return count;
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
