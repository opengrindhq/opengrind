class Solution {
    public int longestIdealString(String s, int k) {
        int n = s.length();
        // best[i] is the longest ideal string that ends at position i. Alone, a letter is a string of 1.
        int[] best = new int[n];
        int answer = 0;
        for (int i = 0; i < n; i++) {
            best[i] = 1;
            for (int j = 0; j < i; j++) {
                if (Math.abs(s.charAt(i) - s.charAt(j)) <= k) best[i] = Math.max(best[i], best[j] + 1);
            }
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
