class Solution {
    public int[] paintNewArea(int[][] intervals) {
        Set<Integer> painted = new HashSet<>();
        int[] result = new int[intervals.length];
        for (int day = 0; day < intervals.length; day++) {
            int start = intervals[day][0], end = intervals[day][1];
            List<Integer> fresh = new ArrayList<>();
            for (int x = start; x < end; x++) {
                if (!painted.contains(x)) fresh.add(x);
            }
            painted.addAll(fresh);
            result[day] = fresh.size();
        }
        return result;
    }
}
