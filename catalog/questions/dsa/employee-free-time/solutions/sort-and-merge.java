class Solution {
    public List<List<Integer>> freeTime(int[][] schedule) {
        List<int[]> blocks = new ArrayList<>();
        for (int[] flat : schedule)
            for (int i = 0; i + 1 < flat.length; i += 2)
                blocks.add(new int[]{flat[i], flat[i + 1]});
        blocks.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        List<int[]> merged = new ArrayList<>();
        for (int[] block : blocks) {
            int start = block[0], end = block[1];
            if (!merged.isEmpty() && start <= merged.get(merged.size() - 1)[1]) {
                // Overlapping or touching: the kept block ends at the later of the two ends.
                int[] last = merged.get(merged.size() - 1);
                last[1] = Math.max(last[1], end);
            } else {
                merged.add(new int[]{start, end});
            }
        }
        // Each gap runs from the end of one kept block to the start of the next.
        List<List<Integer>> gaps = new ArrayList<>();
        for (int i = 0; i + 1 < merged.size(); i++)
            gaps.add(Arrays.asList(merged.get(i)[1], merged.get(i + 1)[0]));
        return gaps;
    }
}
