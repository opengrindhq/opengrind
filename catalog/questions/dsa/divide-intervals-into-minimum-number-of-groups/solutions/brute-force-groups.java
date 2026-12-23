class Solution {
    public int minGroups(int[][] intervals) {
        int[][] sortedIvs = intervals.clone();
        Arrays.sort(sortedIvs, (a, b) -> Integer.compare(a[0], b[0]));
        List<Integer> groups = new ArrayList<>(); // for each group, the end of its latest interval
        for (int[] iv : sortedIvs) {
            int start = iv[0], end = iv[1];
            boolean placed = false;
            for (int i = 0; i < groups.size(); i++) {
                int lastEnd = groups.get(i);
                if (lastEnd < start) {
                    groups.set(i, end);
                    placed = true;
                    break;
                }
            }
            if (!placed) {
                groups.add(end); // every group covers start: open a new one
            }
        }
        return groups.size();
    }
}
