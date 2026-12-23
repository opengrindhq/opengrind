class Solution {
    public List<String> maxNumOfSubstrings(String s) {
        int n = s.length();
        int[] first = new int[26], last = new int[26];
        Arrays.fill(first, -1);
        Arrays.fill(last, -1);
        for (int i = 0; i < n; i++) {
            int c = s.charAt(i) - 'a';
            if (first[c] < 0) first[c] = i;
            last[c] = i;
        }
        // Each letter gives at most one candidate: the smallest good substring that starts at its first occurrence.
        List<int[]> spans = new ArrayList<>();  // {right, left}
        for (int c = 0; c < 26; c++) {
            if (first[c] < 0) continue;
            int left = first[c], right = last[c];
            boolean closed = true;
            for (int j = left; j <= right; j++) {
                int inner = s.charAt(j) - 'a';
                if (first[inner] < left) {
                    closed = false;
                    break;
                }
                right = Math.max(right, last[inner]);
            }
            if (closed) spans.add(new int[]{right, left});
        }
        spans.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int m = spans.size();
        int[] rights = new int[m];
        for (int i = 0; i < m; i++) rights[i] = spans.get(i)[0];
        // State k uses only the first k spans: its count, total length and the chosen spans.
        int[] count = new int[m + 1];
        long[] total = new long[m + 1];
        List<List<Integer>> chosen = new ArrayList<>();
        for (int i = 0; i <= m; i++) chosen.add(new ArrayList<>());
        for (int i = 1; i <= m; i++) {
            int right = spans.get(i - 1)[0], left = spans.get(i - 1)[1];
            // The number of spans that end before this one starts.
            int fits = lowerBound(rights, left);
            int length = right - left + 1;
            int candCount = count[fits] + 1;
            long candTotal = total[fits] + length;
            if (candCount > count[i - 1] || (candCount == count[i - 1] && candTotal < total[i - 1])) {
                count[i] = candCount;
                total[i] = candTotal;
                List<Integer> next = new ArrayList<>(chosen.get(fits));
                next.add(i - 1);
                chosen.set(i, next);
            } else {
                count[i] = count[i - 1];
                total[i] = total[i - 1];
                chosen.set(i, new ArrayList<>(chosen.get(i - 1)));
            }
        }
        List<String> result = new ArrayList<>();
        for (int k : chosen.get(m)) {
            int right = spans.get(k)[0], left = spans.get(k)[1];
            result.add(s.substring(left, right + 1));
        }
        return result;
    }

    private int lowerBound(int[] arr, int target) {
        int lo = 0, hi = arr.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (arr[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
