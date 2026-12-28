import java.util.*;

class Solution {
    public int[] maximumSumQueries(int[] nums1, int[] nums2, int[][] queries) {
        int n = nums1.length, q = queries.length;
        int[] sorted = nums2.clone();
        Arrays.sort(sorted);
        int[] ys = new int[n];
        int m = 0;
        for (int v : sorted) {
            if (m == 0 || ys[m - 1] != v) {
                ys[m++] = v;
            }
        }
        // Fenwick tree over places: the highest second value has place 1, so a threshold keeps places 1 to last.
        int[] tree = new int[m + 1];
        Arrays.fill(tree, -1);
        Integer[] byFirst = new Integer[n];
        for (int j = 0; j < n; j++) byFirst[j] = j;
        Arrays.sort(byFirst, (a, b) -> Integer.compare(nums1[b], nums1[a]));
        Integer[] order = new Integer[q];
        for (int i = 0; i < q; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(queries[b][0], queries[a][0]));
        int[] answer = new int[q];
        Arrays.fill(answer, -1);
        int p = 0;
        for (int i : order) {
            int x = queries[i][0], y = queries[i][1];
            while (p < n && nums1[byFirst[p]] >= x) {
                int j = byFirst[p];
                int value = nums1[j] + nums2[j];
                int place = m - lowerBound(ys, m, nums2[j]);
                for (int pos = place; pos <= m; pos += pos & -pos) {
                    tree[pos] = Math.max(tree[pos], value);
                }
                p++;
            }
            int best = -1;
            int last = m - lowerBound(ys, m, y);
            for (int pos = last; pos > 0; pos -= pos & -pos) {
                best = Math.max(best, tree[pos]);
            }
            answer[i] = best;
        }
        return answer;
    }

    private static int lowerBound(int[] values, int size, int target) {
        int lo = 0, hi = size;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] < target) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
