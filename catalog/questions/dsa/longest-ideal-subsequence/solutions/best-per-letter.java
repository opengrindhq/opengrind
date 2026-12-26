class Solution {
    public int longestIdealString(String s, int k) {
        // best[c] is the longest ideal string seen so far that ends with letter c.
        int[] best = new int[26];
        for (int i = 0; i < s.length(); i++) {
            int x = s.charAt(i) - 'a';
            int lo = Math.max(0, x - k), hi = Math.min(25, x + k);
            int longest = 0;  // the longest string this letter can follow
            for (int c = lo; c <= hi; c++) longest = Math.max(longest, best[c]);
            best[x] = Math.max(best[x], longest + 1);
        }
        int answer = 0;
        for (int b : best) answer = Math.max(answer, b);
        return answer;
    }
}
