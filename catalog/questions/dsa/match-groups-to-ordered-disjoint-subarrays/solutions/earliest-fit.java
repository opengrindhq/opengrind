class Solution {
    public boolean canChoose(List<List<Integer>> groups, int[] nums) {
        int pos = 0;  // the first index no piece has used or passed
        for (List<Integer> group : groups) {
            int size = group.size();
            int start = -1;
            for (int s = pos; s + size <= nums.length; s++) {
                int matched = 0;
                while (matched < size && nums[s + matched] == group.get(matched)) matched++;
                if (matched == size) {
                    start = s;
                    break;
                }
            }
            if (start < 0) return false;
            pos = start + size;  // the next group begins after this piece
        }
        return true;
    }
}
