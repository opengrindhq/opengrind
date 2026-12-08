class Solution {
    public int findMaximumXor(int[] nums) {
        int answer = 0;
        for (int bit = 30; bit >= 0; bit--) {
            answer <<= 1;
            int candidate = answer | 1;
            Set<Integer> prefixes = new HashSet<>();
            for (int x : nums) prefixes.add(x >> bit);
            for (int p : prefixes) {
                if (prefixes.contains(p ^ candidate)) {
                    answer = candidate;
                    break;
                }
            }
        }
        return answer;
    }
}
