class Solution {
    public long[] findXSum(int[] nums, int k, int x) {
        int n = nums.length;
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        int[] distinct = new int[n];
        int m = 0;
        for (int i = 0; i < n; i++) {
            if (i == 0 || sorted[i] != sorted[i - 1]) distinct[m++] = sorted[i];
        }
        int[] ids = new int[n];
        for (int i = 0; i < n; i++) ids[i] = Arrays.binarySearch(distinct, 0, m, nums[i]);

        // Pass 1: every (count, value) pair a value takes as the window slides. The key count * m + id sorts by
        // count, then by value, because ids follow the values.
        int[] cnt = new int[m];
        long[] keys = new long[n];
        for (int i = 0; i < n; i++) {
            if (i >= k) cnt[ids[i - k]]--;
            cnt[ids[i]]++;
            keys[i] = (long) cnt[ids[i]] * m + ids[i];
        }
        Arrays.sort(keys);
        long[] uniq = new long[n];
        int size = 0;
        for (int i = 0; i < n; i++) {
            if (i == 0 || keys[i] != keys[i - 1]) uniq[size++] = keys[i];
        }

        // Pass 2: a Fenwick tree over the ranks marks the live pairs and sums their count * value.
        long[] treeN = new long[size + 1];
        long[] treeS = new long[size + 1];
        Arrays.fill(cnt, 0);
        long live = 0, total = 0;
        long[] result = new long[n - k + 1];
        int out = 0;
        int step = Integer.highestOneBit(size);
        for (int i = 0; i < n; i++) {
            for (int e = 0; e < 2; e++) {
                int v, next;
                if (e == 0) {
                    if (i < k) continue;
                    v = ids[i - k];
                    next = cnt[v] - 1;
                } else {
                    v = ids[i];
                    next = cnt[v] + 1;
                }
                int old = cnt[v];
                if (old > 0) {
                    change(treeN, treeS, rankOf(uniq, size, m, old, v), -1, -(long) old * distinct[v]);
                    live--;
                    total -= (long) old * distinct[v];
                }
                cnt[v] = next;
                if (next > 0) {
                    change(treeN, treeS, rankOf(uniq, size, m, next, v), 1, (long) next * distinct[v]);
                    live++;
                    total += (long) next * distinct[v];
                }
            }
            if (i < k - 1) continue;
            long drop = live - x;
            if (drop <= 0) {
                result[out++] = total;
                continue;
            }
            // Walk down the tree to sum the smallest `drop` live pairs.
            int pos = 0;
            long left = drop, acc = 0;
            for (int s = step; s > 0; s >>= 1) {
                int nxt = pos + s;
                if (nxt <= size && treeN[nxt] <= left) {
                    pos = nxt;
                    left -= treeN[nxt];
                    acc += treeS[nxt];
                }
            }
            result[out++] = total - acc;
        }
        return result;
    }

    private static int rankOf(long[] uniq, int size, int m, int count, int id) {
        return Arrays.binarySearch(uniq, 0, size, (long) count * m + id) + 1;
    }

    private static void change(long[] treeN, long[] treeS, int j, long dn, long ds) {
        for (; j < treeN.length; j += j & -j) {
            treeN[j] += dn;
            treeS[j] += ds;
        }
    }
}
