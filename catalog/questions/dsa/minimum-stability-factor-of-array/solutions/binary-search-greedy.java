class Solution {
    public int minStabilityFactor(int[] nums, int maxC) {
        int n = nums.length;
        List<int[]> levels = new ArrayList<>();
        levels.add(nums);
        while ((1 << levels.size()) <= n) {
            int k = levels.size();
            int half = 1 << (k - 1);
            int[] prev = levels.get(k - 1);
            int[] cur = new int[n - (1 << k) + 1];
            for (int i = 0; i < cur.length; i++) {
                cur[i] = gcd(prev[i], prev[i + half]);
            }
            levels.add(cur);
        }
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (changesNeeded(levels, n, mid) <= maxC) hi = mid;
            else lo = mid + 1;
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
        return gcd(levels.get(j)[start], levels.get(j)[start + length - (1 << j)]) >= 2;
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
