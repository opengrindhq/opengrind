class Solution {
    public int countHousePlacements(int n) {
        long mod = 1000000007L;
        long prev = 1, cur = 2;
        for (int i = 1; i < n; i++) {
            long next = (prev + cur) % mod;
            prev = cur;
            cur = next;
        }
        return (int) (cur * cur % mod);
    }
}
