class Solution {
    public int countCompleteSubstrings(String word, int k) {
        int n = word.length();
        long total = 0;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end < n && Math.abs(word.charAt(end) - word.charAt(end - 1)) <= 2) {
                continue;
            }
            boolean[] seen = new boolean[26];
            int distinct = 0;
            for (int i = start; i < end; i++) {
                int c = word.charAt(i) - 'a';
                if (!seen[c]) {
                    seen[c] = true;
                    distinct++;
                }
            }
            int length = end - start;
            for (int m = 1; m <= Math.min(distinct, length / k); m++) {
                int size = m * k;
                int[] count = new int[26];
                int good = 0;
                for (int r = start; r < end; r++) {
                    int c = word.charAt(r) - 'a';
                    count[c]++;
                    if (count[c] == k) {
                        good++;
                    } else if (count[c] == k + 1) {
                        good--;
                    }
                    if (r - start >= size) {
                        int d = word.charAt(r - size) - 'a';
                        if (count[d] == k) {
                            good--;
                        } else if (count[d] == k + 1) {
                            good++;
                        }
                        count[d]--;
                    }
                    if (r - start >= size - 1 && good == m) {
                        total++;
                    }
                }
            }
            start = end;
        }
        return (int) total;
    }
}
