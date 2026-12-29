class Solution {
    public int countSubarraysWithGcd(int[] nums, int k) {
        Map<Integer, Integer> running = new HashMap<>();
        int total = 0;
        for (int x : nums) {
            Map<Integer, Integer> next = new HashMap<>();
            for (Map.Entry<Integer, Integer> e : running.entrySet()) {
                int h = gcd(e.getKey(), x);
                next.merge(h, e.getValue(), Integer::sum);
            }
            next.merge(x, 1, Integer::sum);
            int hits = next.getOrDefault(k, 0);
            total += hits;
            running = next;
        }
        return total;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
