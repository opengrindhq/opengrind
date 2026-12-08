class Solution {
    public int[] largestDivisibleSubset(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int n = sorted.length;
        int[] size = new int[n];
        int[] prev = new int[n];
        int best = 0;
        for (int i = 0; i < n; i++) {
            size[i] = 1;
            prev[i] = -1;
            // A smaller value can only divide a larger one, so only earlier values are candidates.
            for (int j = 0; j < i; j++) {
                if (sorted[i] % sorted[j] == 0 && size[j] + 1 > size[i]) {
                    size[i] = size[j] + 1;
                    prev[i] = j;
                }
            }
            if (size[i] > size[best]) {
                best = i;
            }
        }
        List<Integer> chain = new ArrayList<>();
        for (int i = best; i != -1; i = prev[i]) {
            chain.add(sorted[i]);
        }
        Collections.reverse(chain);
        return chain.stream().mapToInt(Integer::intValue).toArray();
    }
}
