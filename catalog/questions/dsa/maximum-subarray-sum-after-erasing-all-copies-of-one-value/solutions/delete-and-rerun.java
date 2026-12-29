class Solution {
    private long bestRun(List<Integer> values) {
        long best = values.get(0), current = best;
        for (int i = 1; i < values.size(); i++) {
            long v = values.get(i);
            current = Math.max(current + v, v);
            best = Math.max(best, current);
        }
        return best;
    }

    public long maxSubarraySum(int[] nums) {
        List<Integer> all = new ArrayList<>();
        for (int v : nums) all.add(v);
        long answer = bestRun(all);
        for (int x : new HashSet<>(all)) {
            List<Integer> rest = new ArrayList<>();
            for (int v : nums) {
                if (v != x) rest.add(v);
            }
            if (!rest.isEmpty()) {
                long candidate = bestRun(rest);
                answer = Math.max(answer, candidate);
            }
        }
        return answer;
    }
}
