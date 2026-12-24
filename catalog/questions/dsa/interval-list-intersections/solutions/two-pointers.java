class Solution {
    public int[][] intervalIntersection(int[][] firstList, int[][] secondList) {
        List<int[]> result = new ArrayList<>();
        int i = 0, j = 0;
        while (i < firstList.length && j < secondList.length) {
            int[] first = firstList[i], second = secondList[j];
            int start = Math.max(first[0], second[0]);  // the later start
            int end = Math.min(first[1], second[1]);  // the earlier end
            if (start <= end) result.add(new int[]{start, end});
            // The range that ends first cannot meet any later range from the other list.
            if (first[1] < second[1]) i++;
            else j++;
        }
        return result.toArray(new int[0][]);
    }
}
