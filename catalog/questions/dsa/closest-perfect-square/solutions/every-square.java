class Solution {
    public List<List<Integer>> closestSquares(int[] numbers) {
        List<List<Integer>> result = new ArrayList<>();
        for (int n : numbers) {
            long root = 0;
            long square = 0;
            long bestRoot = 0;
            long bestGap = n;
            while (square < n) {
                root++;
                square = root * root;
                long gap = Math.abs(n - square);
                if (gap < bestGap) {
                    bestRoot = root;
                    bestGap = gap;
                }
            }
            result.add(Arrays.asList((int) (bestRoot * bestRoot), (int) bestGap));
        }
        return result;
    }
}
