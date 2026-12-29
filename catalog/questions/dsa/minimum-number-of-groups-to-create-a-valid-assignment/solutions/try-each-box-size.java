class Solution {
    public int minGroupsForValidAssignment(int[] balls) {
        Map<Integer, Integer> seen = new HashMap<>();
        for (int ball : balls) {
            seen.merge(ball, 1, Integer::sum);
        }
        int[] counts = seen.values().stream().mapToInt(Integer::intValue).toArray();
        int smallest = Arrays.stream(counts).min().getAsInt();
        int best = balls.length;
        for (int size = 1; size <= smallest; size++) {
            int most = size + 1;
            int total = 0;
            boolean fits = true;
            for (int count : counts) {
                int boxes = (count + size) / most;
                total += boxes;
                int spare = count - boxes * size;
                if (spare < 0) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                best = Math.min(best, total);
            }
        }
        return best;
    }
}
