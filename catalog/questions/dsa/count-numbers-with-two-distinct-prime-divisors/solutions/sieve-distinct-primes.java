class Solution {
    public int countTwoPrimeDivisors(int n) {
        int[] distinct = new int[n + 1];
        for (int p = 2; p <= n; p++) {
            if (distinct[p] == 0) {
                for (int m = p; m <= n; m += p) distinct[m]++;
            }
        }
        int answer = 0;
        for (int k = 1; k <= n; k++) {
            if (distinct[k] == 2) answer++;
        }
        return answer;
    }
}
