class Solution {
    public boolean canCross(int[] stones) {
        int n = stones.length;
        // Positions go up to 2^31 - 1, so a jump from one stone can pass the int range.
        Map<Long, Integer> index = new HashMap<>();
        for (int i = 0; i < n; i++) index.put((long) stones[i], i);
        // reach[i] holds the lengths of the last jump with which the frog can land on stone i.
        // The first stone counts as a jump of 0, so the only first jump allowed is 1.
        List<Set<Integer>> reach = new ArrayList<>();
        for (int i = 0; i < n; i++) reach.add(new HashSet<>());
        reach.get(0).add(0);
        for (int i = 0; i < n; i++) {
            for (int last : reach.get(i)) {
                for (int step = last - 1; step <= last + 1; step++) {
                    if (step <= 0) continue;
                    Integer j = index.get((long) stones[i] + step);
                    if (j != null) reach.get(j).add(step);
                }
            }
        }
        return !reach.get(n - 1).isEmpty();
    }
}
