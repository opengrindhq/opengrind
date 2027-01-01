class Solution {
    public long[] countKConstraintSubstrings(String s, int k, int[][] queries) {
        int n = s.length();
        // reach[i]: the furthest end where s[i..reach[i]] has at most k zeros or at most k ones.
        int[] reach = new int[n];
        int zeros = 0, ones = 0, end = -1;
        for (int start = 0; start < n; start++) {
            while (end + 1 < n) {
                int nz = zeros + (s.charAt(end + 1) == '0' ? 1 : 0);
                int no = ones + (s.charAt(end + 1) == '1' ? 1 : 0);
                if (Math.min(nz, no) > k) break;
                zeros = nz;
                ones = no;
                end++;
            }
            reach[start] = end;
            if (s.charAt(start) == '0') zeros--;
            else ones--;
        }

        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            int count = reach[i] - i + 1;
            prefix[i + 1] = prefix[i] + count;
        }

        long[] answers = new long[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int firstFull = Math.max(left, lowerBound(reach, right));
            long m = right - firstFull + 1;
            long before = prefix[firstFull] - prefix[left];
            long full = m * (m + 1) / 2;
            long answer = before + full;
            answers[q] = answer;
        }
        return answers;
    }

    // First index whose reach is at least x. Reach never decreases as the start moves right.
    private static int lowerBound(int[] reach, int x) {
        int lo = 0, hi = reach.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (reach[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
