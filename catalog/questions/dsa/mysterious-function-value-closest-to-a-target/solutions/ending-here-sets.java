class Solution {
    public int closestToTarget(int[] arr, int target) {
        int best = Math.abs(arr[0] - target);
        Set<Integer> endingHere = new HashSet<>();
        for (int x : arr) {
            Set<Integer> next = new HashSet<>();
            for (int v : endingHere) next.add(v & x);
            next.add(x);
            endingHere = next;
            for (int v : endingHere) best = Math.min(best, Math.abs(v - target));
        }
        return best;
    }
}
