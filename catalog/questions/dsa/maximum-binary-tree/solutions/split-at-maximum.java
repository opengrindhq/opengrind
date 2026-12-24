class Solution {
    // A slice of nums, plus the node and side it hangs from.
    private static class Job {
        final int lo;
        final int hi;
        final TreeNode parent;
        final String side;

        Job(int lo, int hi, TreeNode parent, String side) {
            this.lo = lo;
            this.hi = hi;
            this.parent = parent;
            this.side = side;
        }
    }

    public TreeNode constructMaximumBinaryTree(int[] nums) {
        // An explicit list of jobs keeps a 1000-deep tree from overflowing the call stack.
        TreeNode root = null;
        Deque<Job> jobs = new ArrayDeque<>();
        jobs.push(new Job(0, nums.length, null, ""));
        while (!jobs.isEmpty()) {
            Job job = jobs.pop();
            int lo = job.lo, hi = job.hi;
            int size = hi - lo;
            if (size == 0) continue;
            int top = lo;
            for (int i = lo + 1; i < hi; i++) {
                if (nums[i] > nums[top]) top = i;
            }
            TreeNode node = new TreeNode(nums[top], null, null);
            if (job.parent == null) {
                root = node;
            } else if (job.side.equals("left")) {
                job.parent.left = node;
            } else {
                job.parent.right = node;
            }
            jobs.push(new Job(lo, top, node, "left"));
            jobs.push(new Job(top + 1, hi, node, "right"));
        }
        return root;
    }
}
