class Solution {
    public int countCompleteSubstrings(String word, int k) {
        int n = word.length();
        int total = 0;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end < n) {
                int gap = Math.abs(word.charAt(end) - word.charAt(end - 1));
                if (gap <= 2) {
                    continue;
                }
            }
            // The letters from start to end - 1 are one piece: no neighbours in it are more than two apart.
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
                // A window of m * k letters is complete when m letters appear exactly k times each.
                int size = m * k;
                int[] count = new int[26];
                int good = 0; // letters that appear exactly k times in the window
                int left = start;
                int last = start + size - 1; // the window is full once right gets here
                for (int right = start; right < end; right++) {
                    int joins = word.charAt(right) - 'a';
                    count[joins]++;
                    if (count[joins] == k) {
                        good++;
                    } else if (count[joins] == k + 1) {
                        good--;
                    }
                    if (right > last) {
                        int leaves = word.charAt(left) - 'a';
                        if (count[leaves] == k) {
                            good--;
                        } else if (count[leaves] == k + 1) {
                            good++;
                        }
                        count[leaves]--;
                        left++;
                    }
                    if (right >= last && good == m) {
                        total++;
                    }
                }
            }
            start = end;
        }
        return total;
    }
}
