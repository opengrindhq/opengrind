class Solution {
    public List<Integer> majorityElement(int[] nums) {
        int n = nums.length;
        Integer first = null, second = null;
        int firstVotes = 0, secondVotes = 0;
        for (int value : nums) {
            // Look for a match before filling an empty place, so no value takes both.
            if (first != null && value == first) {
                firstVotes++;
            } else if (second != null && value == second) {
                secondVotes++;
            } else if (firstVotes == 0) {
                first = value; firstVotes = 1;
            } else if (secondVotes == 0) {
                second = value; secondVotes = 1;
            } else {
                // Three different values leave together: this one and a copy of each candidate.
                firstVotes--;
                secondVotes--;
            }
        }
        List<Integer> result = new ArrayList<>();
        for (Integer candidate : new Integer[]{first, second}) {
            if (candidate == null) continue;
            int count = 0;
            for (int value : nums) if (value == candidate) count++;
            int tripled = 3 * count;
            if (tripled > n) result.add(candidate);
        }
        return result;
    }
}
