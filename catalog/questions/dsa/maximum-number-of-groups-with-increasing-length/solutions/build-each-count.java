class Solution {
    public int maxIncreasingGroups(int[] usageLimits) {
        int best = 0;
        for (int count = 1; count <= usageLimits.length; count++) {
            int[] left = usageLimits.clone();  // uses each number still has
            List<List<Integer>> built = new ArrayList<>();
            for (int size = count; size > 0; size--) {  // the longest group first
                List<Integer> ready = new ArrayList<>();
                for (int number = 0; number < left.length; number++) {
                    if (left[number] > 0) ready.add(number);
                }
                if (ready.size() < size) break;
                ready.sort((a, b) -> Integer.compare(left[b], left[a]));  // most uses left first
                List<Integer> group = new ArrayList<>(ready.subList(0, size));
                for (int number : group) left[number]--;
                built.add(group);
            }
            if (built.size() < count) break;
            best = count;
        }
        return best;
    }
}
