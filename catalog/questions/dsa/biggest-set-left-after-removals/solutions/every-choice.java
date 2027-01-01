class Solution {
    private void choose(int[] values, int i, int half, List<Integer> kept, List<List<Integer>> ways) {
        if (kept.size() == half) {
            ways.add(new ArrayList<>(kept));
            return;
        }
        if (i == values.length) return;
        kept.add(values[i]);
        choose(values, i + 1, half, kept, ways);
        kept.remove(kept.size() - 1);
        choose(values, i + 1, half, kept, ways);
    }

    public int largestSetSize(int[] first, int[] second) {
        int half = first.length / 2;
        // Every way to choose which half of each list stays.
        List<List<Integer>> firstWays = new ArrayList<>();
        List<List<Integer>> secondWays = new ArrayList<>();
        choose(first, 0, half, new ArrayList<>(), firstWays);
        choose(second, 0, half, new ArrayList<>(), secondWays);
        int best = 0;
        for (List<Integer> kept : firstWays) {
            for (List<Integer> other : secondWays) {
                Set<Integer> together = new HashSet<>(kept);
                together.addAll(other);
                best = Math.max(best, together.size());
            }
        }
        return best;
    }
}
