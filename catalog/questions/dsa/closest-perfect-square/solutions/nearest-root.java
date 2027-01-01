class Solution {
    public List<List<Integer>> closestSquares(int[] numbers) {
        List<List<Integer>> result = new ArrayList<>();
        for (int n : numbers) {
            long low = (long) Math.sqrt(n);
            while (low * low > n) low--;
            while ((low + 1) * (low + 1) <= n) low++;
            long high = low + 1;
            long below = low * low;
            long above = high * high;
            long down = n - below;
            long up = above - n;
            if (down <= up) {
                result.add(Arrays.asList((int) below, (int) down));
            } else {
                result.add(Arrays.asList((int) above, (int) up));
            }
        }
        return result;
    }
}
