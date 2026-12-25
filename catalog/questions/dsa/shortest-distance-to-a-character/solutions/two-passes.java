class Solution {
    public int[] shortestToChar(String s, char c) {
        int n = s.length();
        int[] answer = new int[n];
        java.util.Arrays.fill(answer, n);
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == c) last = i;
            if (last >= 0) {
                int gap = i - last;
                answer[i] = gap;
            }
        }
        last = -1;
        for (int i = n - 1; i >= 0; i--) {
            if (s.charAt(i) == c) last = i;
            if (last >= 0) {
                int gap = last - i;
                answer[i] = Math.min(answer[i], gap);
            }
        }
        return answer;
    }
}
