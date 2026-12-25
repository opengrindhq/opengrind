class Solution {
    public int subarrayBitwiseOrs(int[] arr) {
        Set<Integer> everything = new HashSet<>();
        // The distinct ORs of the runs that end at the current position.
        Set<Integer> endingHere = new HashSet<>();
        for (int x : arr) {
            List<Integer> candidates = new ArrayList<>();
            for (int y : endingHere) candidates.add(y | x);  // every earlier run, longer by x
            candidates.add(x);                               // and x as a run of its own
            endingHere = new HashSet<>(candidates);
            everything.addAll(endingHere);
        }
        return everything.size();
    }
}
