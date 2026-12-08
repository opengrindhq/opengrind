class Solution {
    public int countEqualSubarrays(int[] arr) {
        Map<Integer, Integer> seen = new HashMap<>();
        seen.put(0, 1);
        int balance = 0;
        int total = 0;
        for (int x : arr) {
            balance += (x == 1) ? 1 : -1;
            int before = seen.getOrDefault(balance, 0);
            total += before;
            seen.put(balance, before + 1);
        }
        return total;
    }
}
