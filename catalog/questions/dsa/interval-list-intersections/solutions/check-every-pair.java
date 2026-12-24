class Solution {
    public int[][] intervalIntersection(int[][] firstList, int[][] secondList) {
        List<int[]> result = new ArrayList<>();
        for (int[] first : firstList) {
            for (int[] second : secondList) {
                int start = Math.max(first[0], second[0]);  // the later start
                int end = Math.min(first[1], second[1]);  // the earlier end
                if (start <= end) result.add(new int[]{start, end});
            }
        }
        return result.toArray(new int[0][]);
    }
}
