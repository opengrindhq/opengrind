class Solution {
    public int subarrayBitwiseOrs(int[] arr) {
        Set<Integer> everything = new HashSet<>();
        // The distinct ORs of the runs that end at the current position.
        Set<Integer> endingHere = new HashSet<>();
        for (int x : arr) {
            Set<Integer> next = new HashSet<>();
            next.add(x);
            for (int y : endingHere) next.add(y | x);
            endingHere = next;
            everything.addAll(endingHere);
        }
        return everything.size();
    }
}
