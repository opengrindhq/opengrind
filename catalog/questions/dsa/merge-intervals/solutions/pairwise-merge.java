class Solution {
    public int[][] merge(int[][] intervals) {
        List<int[]> groups = new ArrayList<>(Arrays.asList(intervals));
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < groups.size() && !changed; i++) {
                for (int j = i + 1; j < groups.size(); j++) {
                    int[] a = groups.get(i), b = groups.get(j);
                    if (a[0] <= b[1] && b[0] <= a[1]) {
                        groups.set(i, new int[] {Math.min(a[0], b[0]), Math.max(a[1], b[1])});
                        groups.remove(j);
                        changed = true;
                        break;
                    }
                }
            }
        }
        groups.sort((a, b) -> Integer.compare(a[0], b[0]));
        return groups.toArray(new int[0][]);
    }
}
