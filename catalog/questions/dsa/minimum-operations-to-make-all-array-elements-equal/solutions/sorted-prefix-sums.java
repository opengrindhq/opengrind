class Solution {
    public long[] minOperations(int[] nums, int[] queries) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        long[] prefix = new long[n + 1]; // prefix[k] is the sum of the k smallest values
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        long total = prefix[n];
        long[] answers = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            long target = queries[j];
            // Binary search: how many values are at most the target?
            int left = 0, right = n;
            while (left < right) {
                int mid = (left + right) / 2;
                if (values[mid] <= target) left = mid + 1;
                else right = mid;
            }
            int smallCount = left;
            int largeCount = n - smallCount;
            long smallSum = prefix[smallCount];
            long largeSum = total - smallSum;
            long smallBlock = smallCount * target;
            long largeBlock = largeCount * target;
            long rise = smallBlock - smallSum; // steps up, for the values at most the target
            long fall = largeSum - largeBlock; // steps down, for the values above it
            answers[j] = rise + fall;
        }
        return answers;
    }
}
