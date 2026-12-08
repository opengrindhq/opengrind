class Solution {
    public List<Boolean> isArraySpecial(int[] nums, int[][] queries) {
        int n = nums.length;
        // badSoFar[i] counts the neighbouring pairs, up to index i, whose two numbers share a parity.
        int[] badSoFar = new int[n];
        for (int i = 1; i < n; i++) {
            boolean sameParity = (nums[i] - nums[i - 1]) % 2 == 0;
            badSoFar[i] = badSoFar[i - 1] + (sameParity ? 1 : 0);
        }
        List<Boolean> result = new ArrayList<>();
        for (int[] query : queries) {
            result.add(badSoFar[query[1]] == badSoFar[query[0]]);
        }
        return result;
    }
}
