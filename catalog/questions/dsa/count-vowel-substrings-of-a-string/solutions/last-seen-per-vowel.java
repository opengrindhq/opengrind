class Solution {
    public int countVowelSubstrings(String word) {
        String vowels = "aeiou";
        int total = 0;
        int runStart = 0;
        int[] lastSeen = new int[5];
        Arrays.fill(lastSeen, -1);
        for (int end = 0; end < word.length(); end++) {
            int v = vowels.indexOf(word.charAt(end));
            if (v < 0) {
                runStart = end + 1;
                Arrays.fill(lastSeen, -1);
                continue;
            }
            lastSeen[v] = end;
            int earliest = Integer.MAX_VALUE;
            for (int last : lastSeen) earliest = Math.min(earliest, last);
            if (earliest >= 0) {
                int starts = earliest - runStart + 1;
                total += starts;
            }
        }
        return total;
    }
}
