class Solution {
    public int[][] removeInterval(int[][] intervals, int[] toBeRemoved) {
        int ra = toBeRemoved[0], rb = toBeRemoved[1];
        List<int[]> result = new ArrayList<>();
        for (int[] iv : intervals) {
            int a = iv[0], b = iv[1];
            if (a < ra) result.add(new int[]{a, Math.min(b, ra)});
            if (rb < b) result.add(new int[]{Math.max(a, rb), b});
        }
        return result.toArray(new int[0][]);
    }
}
