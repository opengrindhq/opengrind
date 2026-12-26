class Solution {
    public int[] maxActiveSectionsAfterTrade(String s, int[][] queries) {
        int n = s.length();
        int total = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '1') total++;
        }
        List<Integer> startList = new ArrayList<>(), endList = new ArrayList<>();
        for (int i = 0; i < n; ) {
            if (s.charAt(i) == '1') {
                int j = i;
                while (j + 1 < n && s.charAt(j + 1) == '1') j++;
                startList.add(i);
                endList.add(j);
                i = j + 1;
            } else {
                i++;
            }
        }
        int count = startList.size();
        int[] starts = new int[count], ends = new int[count];
        for (int k = 0; k < count; k++) {
            starts[k] = startList.get(k);
            ends[k] = endList.get(k);
        }
        int[] zl = new int[count], zr = new int[count];  // zeros on the left and right of each block, in the whole string
        for (int k = 0; k < count; k++) {
            zl[k] = starts[k] - (k > 0 ? ends[k - 1] : -1) - 1;
            zr[k] = (k + 1 < count ? starts[k + 1] : n) - ends[k] - 1;
        }
        int levels = 1;
        while ((1 << levels) <= count) levels++;
        int[][] table = new int[levels][];
        table[0] = new int[count];
        for (int k = 0; k < count; k++) table[0][k] = zl[k] + zr[k];
        for (int j = 1; j < levels; j++) {
            int len = count - (1 << j) + 1;
            table[j] = new int[len];
            for (int k = 0; k < len; k++) {
                table[j][k] = Math.max(table[j - 1][k], table[j - 1][k + (1 << (j - 1))]);
            }
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            // First block starting after l, and last block ending before r.
            int kLeft = firstAbove(starts, l);
            int kRight = firstAtLeast(ends, r) - 1;
            int gain = 0;
            if (kLeft <= kRight) {
                // Only the first and last blocks can have zeros cut off by the query.
                int[] edges = {kLeft, kRight};
                for (int k : edges) {
                    int left = Math.min(zl[k], starts[k] - l);
                    int right = Math.min(zr[k], r - ends[k]);
                    gain = Math.max(gain, left + right);
                }
                if (kLeft + 1 <= kRight - 1) {
                    int lo = kLeft + 1, hi = kRight - 1;
                    int level = 31 - Integer.numberOfLeadingZeros(hi - lo + 1);
                    gain = Math.max(gain, Math.max(table[level][lo], table[level][hi - (1 << level) + 1]));
                }
            }
            answers[q] = total + gain;
        }
        return answers;
    }

    // Index of the first element greater than x in a sorted array.
    private static int firstAbove(int[] arr, int x) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // Index of the first element at least x in a sorted array.
    private static int firstAtLeast(int[] arr, int x) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
