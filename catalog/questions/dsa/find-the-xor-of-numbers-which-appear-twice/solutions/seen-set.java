class Solution {
    public int xorOfDuplicates(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        int answer = 0;
        for (int x : nums) {
            if (seen.contains(x)) {
                answer ^= x;
            } else {
                seen.add(x);
            }
        }
        return answer;
    }
}
