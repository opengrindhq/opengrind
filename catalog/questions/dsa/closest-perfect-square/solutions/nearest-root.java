class Solution {
    public List<List<Integer>> closestSquares(int[] numbers) {
        List<List<Integer>> result = new ArrayList<>();
        for (int n : numbers) {
            long low = (long) Math.sqrt(n);
            while (low * low > n) low--;
            while ((low + 1) * (low + 1) <= n) low++;
            long high = low + 1;
            long down = n - low * low;
            long up = high * high - n;
            if (down <= up) {
                result.add(Arrays.asList((int) (low * low), (int) down));
            } else {
                result.add(Arrays.asList((int) (high * high), (int) up));
            }
        }
        return result;
    }
}
