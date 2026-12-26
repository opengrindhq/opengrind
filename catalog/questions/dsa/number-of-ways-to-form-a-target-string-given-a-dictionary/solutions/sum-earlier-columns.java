class Solution {
    public int numWays(String[] words, String target) {
        final long MOD = 1_000_000_007L;
        int width = words[0].length();
        // letterCount[k][code]: how many words hold that letter in column k.
        long[][] letterCount = new long[width][26];
        for (String word : words) {
            for (int k = 0; k < width; k++) letterCount[k][word.charAt(k) - 'a']++;
        }
        // ends[k]: how many ways there are to spell the letters so far, with the latest one taken from column k.
        long[] ends = new long[width];
        for (int k = 0; k < width; k++) ends[k] = letterCount[k][target.charAt(0) - 'a'];
        for (int i = 1; i < target.length(); i++) {
            int code = target.charAt(i) - 'a';
            long[] newEnds = new long[width];
            for (int k = 0; k < width; k++) {
                // A column can only follow the columns before it, so add up all of those again for each column.
                long total = 0;
                for (int j = 0; j < k; j++) total += ends[j];
                long count = letterCount[k][code];
                newEnds[k] = total * count % MOD;
            }
            ends = newEnds;
        }
        long answer = 0;
        for (long ways : ends) answer = (answer + ways) % MOD;
        return (int) answer;
    }
}
