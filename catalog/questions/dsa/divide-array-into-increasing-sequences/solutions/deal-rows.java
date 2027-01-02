class Solution {
    public String divideIntoIncreasing(int[] nums, int k) {
        int groups = 1;
        while ((long) groups * k <= nums.length) {
            List<List<Integer>> rows = new ArrayList<>();
            for (int g = 0; g < groups; g++) rows.add(new ArrayList<>());
            boolean fits = true;
            for (int i = 0; i < nums.length; i++) {
                int x = nums[i];
                List<Integer> row = rows.get(i % groups);  // deal the numbers to the rows in turn
                if (!row.isEmpty() && row.get(row.size() - 1) >= x) {
                    fits = false;  // this row would stop going up
                    break;
                }
                row.add(x);
            }
            if (fits) return "YES";
            groups++;
        }
        return "NO";
    }
}
