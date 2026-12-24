class Solution {
    public boolean uniqueOccurrences(int[] arr) {
        int[] ordered = arr.clone();  // a sorted copy: equal values end up side by side
        Arrays.sort(ordered);
        List<Integer> counts = new ArrayList<>();
        int run = 0;
        for (int i = 0; i < ordered.length; i++) {
            int value = ordered[i];
            run++;
            // The run is over at the end of the copy, or when the next value differs.
            if (i + 1 == ordered.length || ordered[i + 1] != value) {
                counts.add(run);
                run = 0;
            }
        }
        return new HashSet<>(counts).size() == counts.size();
    }
}
