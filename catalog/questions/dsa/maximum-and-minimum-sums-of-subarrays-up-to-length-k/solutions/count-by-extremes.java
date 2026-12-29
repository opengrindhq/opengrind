class Solution {
    public long minMaxSubarraySum(int[] nums, int k) {
        int n = nums.length;
        long room = k - 1; // a part may hold this many values besides the one we count for
        long every = pairs(room);
        long total = 0;
        for (String role : new String[] {"largest", "smallest"}) {
            int[][] counts = reach(nums, role);
            int[] starts = counts[0], ends = counts[1];
            for (int i = 0; i < n; i++) {
                long value = nums[i], a = starts[i], b = ends[i];
                long tooLeft = pairs(room - a);
                long tooRight = pairs(room - b);
                long both = pairs(room - a - b); // taken away twice, so added back once
                long count = every - tooLeft - tooRight + both;
                long added = value * count;
                total += added;
            }
        }
        return total;
    }

    // Ways to go x steps left and y steps right with x + y <= m.
    private static long pairs(long m) {
        return m >= 0 ? (m + 1) * (m + 2) / 2 : 0;
    }

    // For each position: how many starts and how many ends keep its value the largest (or smallest).
    // An equal value stops the reach on the left only, so each part belongs to its leftmost one.
    private static int[][] reach(int[] nums, String role) {
        boolean isMax = role.equals("largest");
        int n = nums.length;
        int[] starts = new int[n], ends = new int[n];
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            while (!stack.isEmpty() && (isMax ? nums[stack.peek()] < nums[i] : nums[stack.peek()] > nums[i])) stack.pop();
            int before = stack.isEmpty() ? -1 : stack.peek();
            stack.push(i);
            int left = i - before;
            starts[i] = left;
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.isEmpty() && (isMax ? nums[stack.peek()] <= nums[i] : nums[stack.peek()] >= nums[i])) stack.pop();
            int after = stack.isEmpty() ? n : stack.peek();
            stack.push(i);
            int right = after - i;
            ends[i] = right;
        }
        return new int[][] {starts, ends};
    }
}
