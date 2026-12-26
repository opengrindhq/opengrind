class Solution {
    public int[] maxActiveSectionsAfterTrade(String s, int[][] queries) {
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') total++;
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            String t = "1" + s.substring(l, r + 1) + "1";
            List<int[]> blocks = new ArrayList<>();  // {character, length} of each block of t
            int i = 0;
            while (i < t.length()) {
                int j = i;
                while (j + 1 < t.length() && t.charAt(j + 1) == t.charAt(i)) j++;
                blocks.add(new int[] {t.charAt(i), j - i + 1});
                i = j + 1;
            }
            int gain = 0;
            // Blocks alternate, so a block of ones in the middle has zeros on both sides.
            for (int k = 1; k < blocks.size() - 1; k++) {
                if (blocks.get(k)[0] == '1') {
                    int left = blocks.get(k - 1)[1];
                    int right = blocks.get(k + 1)[1];
                    gain = Math.max(gain, left + right);
                }
            }
            answers[q] = total + gain;
        }
        return answers;
    }
}
