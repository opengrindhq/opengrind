class Solution {
    public long countPairs(int[] arr, int k) {
        HashMap<Integer, Integer> seen = new HashMap<>();
        long total = 0;
        for (int x : arr) {
            int r = x % k;
            int need = (k - r) % k;
            total += seen.getOrDefault(need, 0);
            seen.merge(r, 1, Integer::sum);
        }
        return total;
    }
}
