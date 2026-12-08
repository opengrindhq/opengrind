class Solution {
    public int countSubarraysWithGcd(int[] nums, int k) {
        Map<Integer, Integer> running = new HashMap<>();
        int total = 0;
        for (int x : nums) {
            Map<Integer, Integer> next = new HashMap<>();
            for (Map.Entry<Integer, Integer> e : running.entrySet()) {
                next.merge(gcd(e.getKey(), x), e.getValue(), Integer::sum);
            }
            next.merge(x, 1, Integer::sum);
            total += next.getOrDefault(k, 0);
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
