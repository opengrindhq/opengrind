class Solution {
    public int closestToTarget(int[] arr, int target) {
        int best = Math.abs(arr[0] - target);
        // The different ANDs of the ranges that end at the current position.
        Set<Integer> endingHere = new HashSet<>();
        for (int x : arr) {
            List<Integer> candidates = new ArrayList<>();
            for (int v : endingHere) candidates.add(v & x);  // every earlier range, longer by x
            candidates.add(x);                               // and x as a range of its own
            endingHere = new HashSet<>(candidates);
            List<Integer> gaps = new ArrayList<>();
            for (int v : endingHere) gaps.add(Math.abs(v - target));
            best = Math.min(best, Collections.min(gaps));
        }
        return best;
    }
}
