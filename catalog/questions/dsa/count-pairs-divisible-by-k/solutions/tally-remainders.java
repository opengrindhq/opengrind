class Solution {
    public long countPairs(int[] arr, int k) {
        HashMap<Integer, Integer> seen = new HashMap<>(); // remainder -> how many earlier values leave it
        long total = 0;
        for (int x : arr) {
            int r = x % k;
            int need = (k - r) % k; // the outer % k turns k into 0 when r is 0
            int partners = seen.getOrDefault(need, 0);
            total += partners;
            seen.merge(r, 1, Integer::sum);
        }
        return total;
    }
}
