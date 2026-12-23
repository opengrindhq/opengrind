class Solution {
    public int findMaxLength(int[] nums) {
        Map<Integer, Integer> firstSeen = new HashMap<>();
        firstSeen.put(0, -1); // total 0 comes before the list
        int balance = 0;
        int best = 0;
        for (int i = 0; i < nums.length; i++) {
            balance += nums[i] == 1 ? 1 : -1;
            int length = 0;
            if (firstSeen.containsKey(balance)) {
                int before = firstSeen.get(balance);
                length = i - before; // the values after before, up to i, cancel out
            } else {
                firstSeen.put(balance, i); // only the first position, never a later one
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
