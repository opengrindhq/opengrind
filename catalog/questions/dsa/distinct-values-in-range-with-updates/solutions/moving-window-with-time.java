class Solution {
    public int[] distinctInRanges(int[] nums, int[][] ops) {
        int[] updPos = new int[ops.length];
        int[] updVal = new int[ops.length];
        int updates = 0;
        int block = Math.max(1, (int) Math.round(Math.pow(nums.length, 2.0 / 3.0)));
        int largest = 0;
        for (int value : nums) largest = Math.max(largest, value);
        List<int[]> queries = new ArrayList<>();
        for (int[] op : ops) {
            if (op[0] == 1) {
                int i = op[1], j = op[2];
                queries.add(new int[]{(i - 1) / block, (j - 1) / block, updates, i, j, queries.size()});
            } else {
                updPos[updates] = op[1];
                updVal[updates] = op[2];
                largest = Math.max(largest, op[2]);
                updates++;
            }
        }
        int[] arr = new int[nums.length + 1]; // positions start at 1, so slot 0 is unused
        System.arraycopy(nums, 0, arr, 1, nums.length);
        queries.sort((a, b) -> { // by block of l, then block of r, then updates before
            if (a[0] != b[0]) return Integer.compare(a[0], b[0]);
            if (a[1] != b[1]) return Integer.compare(a[1], b[1]);
            return Integer.compare(a[2], b[2]);
        });
        int[] freq = new int[largest + 1];
        int distinct = 0;
        int[] answers = new int[queries.size()];
        int left = 1, right = 0, done = 0;
        for (int[] q : queries) {
            int t = q[2], l = q[3], r = q[4], idx = q[5];
            while (done != t) {
                boolean forward = done < t;
                int k = forward ? done : done - 1;
                int p = updPos[k];
                int newVal = updVal[k];
                int old = arr[p];
                arr[p] = newVal;
                updVal[k] = old;
                if (left <= p && p <= right) {
                    if (freq[old] == 1) distinct--;
                    freq[old]--;
                    if (freq[newVal] == 0) distinct++;
                    freq[newVal]++;
                }
                done = forward ? k + 1 : k;
            }
            while (right < r) {
                int x = arr[right + 1];
                if (freq[x] == 0) distinct++;
                freq[x]++;
                right++;
            }
            while (left > l) {
                int x = arr[left - 1];
                if (freq[x] == 0) distinct++;
                freq[x]++;
                left--;
            }
            while (right > r) {
                int x = arr[right];
                if (freq[x] == 1) distinct--;
                freq[x]--;
                right--;
            }
            while (left < l) {
                int x = arr[left];
                if (freq[x] == 1) distinct--;
                freq[x]--;
                left++;
            }
            answers[idx] = distinct;
        }
        return answers;
    }
}
