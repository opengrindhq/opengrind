class Solution {
    public int minStabilityFactor(int[] nums, int maxC) {
        int n = nums.length;
        List<int[]> levels = new ArrayList<>(); // levels[j][i] is the GCD of the 2^j entries from index i
        levels.add(nums);
        while ((1 << levels.size()) <= n) {
            int k = levels.size();
            int span = 1 << k; // length of the new blocks
            int half = 1 << (k - 1);
            int[] prev = levels.get(k - 1);
            int[] cur = new int[n - span + 1];
            for (int i = 0; i < cur.length; i++) {
                int first = prev[i];
                int second = prev[i + half];
                cur[i] = gcd(first, second);
            }
            levels.add(cur);
        }
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            int needed = changesNeeded(levels, n, mid);
            if (needed <= maxC) hi = mid; // every bigger limit fits too; mid may still be the smallest
            else lo = mid + 1; // every smaller limit needs at least as many changes
        }
        return lo;
    }

    private static int changesNeeded(List<int[]> levels, int n, int longest) {
        int length = longest + 1;
        int count = 0;
        int last = -1;
        for (int s = 0; s + length <= n; s++) {
            if (last < s && good(levels, s, length)) {
                last = s + length - 1;
                count++;
            }
        }
        return count;
    }

    private static boolean good(List<int[]> levels, int start, int length) {
        int j = 0;
        while ((1 << (j + 1)) <= length) j++;
        int size = 1 << j; // the longest stored block that fits
        int front = levels.get(j)[start];
        int tail = start + length - size; // the last block ends where the window ends
        int back = levels.get(j)[tail];
        int shared = gcd(front, back);
        return shared >= 2;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
