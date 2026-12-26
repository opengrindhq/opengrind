class Solution {
    public List<Boolean> isArraySpecial(int[] nums, int[][] queries) {
        int n = nums.length;
        // badSoFar[i] counts the neighbouring pairs, ending at index i or before it, whose two numbers share a parity.
        int[] badSoFar = new int[n];
        for (int i = 1; i < n; i++) {
            int prev = nums[i - 1];
            int cur = nums[i];
            boolean sameParity = (cur - prev) % 2 == 0;
            int adds = sameParity ? 1 : 0;
            badSoFar[i] = badSoFar[i - 1] + adds;
        }
        List<Boolean> answers = new ArrayList<>();
        for (int[] query : queries) {
            int left = query[0], right = query[1];
            // The pair ending at left starts outside the range, so taking away the count at left is right.
            int upToRight = badSoFar[right];
            int upToLeft = badSoFar[left];
            int badInside = upToRight - upToLeft;
            answers.add(badInside == 0);
        }
        return answers;
    }
}
