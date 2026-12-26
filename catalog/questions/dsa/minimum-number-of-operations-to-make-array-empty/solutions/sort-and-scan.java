class Solution {
    public int minOperations(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int total = 0;
        int start = 0;
        for (int end = 1; end <= ordered.length; end++) {
            if (end == ordered.length || ordered[end] != ordered[start]) {
                int count = end - start;
                if (count == 1) return -1;
                int moves = (count + 2) / 3;
                total += moves;
                start = end;
            }
        }
        return total;
    }
}
