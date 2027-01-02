class Solution {
    public int maxActiveSectionsAfterTrade(String s) {
        int n = s.length();
        List<int[]> runs = new ArrayList<>();
        int ones = 0;
        for (int i = 0; i < n;) {
            int j = i;
            while (j < n && s.charAt(j) == s.charAt(i)) j++;
            runs.add(new int[]{s.charAt(i), j - i});
            if (s.charAt(i) == '1') ones += j - i;
            i = j;
        }
        int best = 0;
        for (int k = 1; k + 1 < runs.size(); k++) {
            if (runs.get(k)[0] == '1') {
                int left = runs.get(k - 1)[1];
                int right = runs.get(k + 1)[1];
                int gain = left + right;
                best = Math.max(best, gain);
            }
        }
        return ones + best;
    }
}
