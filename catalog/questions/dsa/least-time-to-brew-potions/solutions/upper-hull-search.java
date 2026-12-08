class Solution {
    public long minTime(int[] skill, int[] mana) {
        int n = skill.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        // Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
        long[] hx = new long[n];
        long[] hy = new long[n];
        int size = 0;
        for (int i = 0; i < n; i++) {
            long x = prefix[i], y = prefix[i + 1];
            while (size >= 2) {
                long cross = (hx[size - 1] - hx[size - 2]) * (y - hy[size - 2])
                        - (hy[size - 1] - hy[size - 2]) * (x - hx[size - 2]);
                if (cross < 0) break;
                size--;
            }
            hx[size] = x;
            hy[size] = y;
            size++;
        }
        long total = 0;
        int m = mana.length;
        for (int j = 0; j + 1 < m; j++) {
            long a = mana[j], b = mana[j + 1];
            int lo = 0, hi = size - 1;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                long dx = hx[mid + 1] - hx[mid];
                long dy = hy[mid + 1] - hy[mid];
                if (a * dy <= b * dx) hi = mid;
                else lo = mid + 1;
            }
            total += a * hy[lo] - b * hx[lo];
        }
        return total + prefix[n] * mana[m - 1];
    }
}
