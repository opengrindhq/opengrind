class Solution {
    public List<Integer> majorityElement(int[] nums) {
        Integer first = null, second = null;
        int firstVotes = 0, secondVotes = 0;
        for (int v : nums) {
            if (first != null && v == first) {
                firstVotes++;
            } else if (second != null && v == second) {
                secondVotes++;
            } else if (firstVotes == 0) {
                first = v; firstVotes = 1;
            } else if (secondVotes == 0) {
                second = v; secondVotes = 1;
            } else {
                firstVotes--;
                secondVotes--;
            }
        }
        List<Integer> result = new ArrayList<>();
        for (Integer c : new Integer[]{first, second}) {
            if (c == null) continue;
            int count = 0;
            for (int v : nums) if (v == c) count++;
            if (3 * count > nums.length) result.add(c);
        }
        return result;
    }
}
