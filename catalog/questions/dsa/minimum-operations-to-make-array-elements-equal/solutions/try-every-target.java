class Solution {
    public int minOperations(int[] arr) {
        int best = arr.length;
        Set<Integer> targets = new HashSet<>();
        for (int x : arr) targets.add(x);
        for (int target : targets) {
            // One operation for each element that is not the target yet.
            int cost = 0;
            for (int x : arr) {
                if (x != target) cost++;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
