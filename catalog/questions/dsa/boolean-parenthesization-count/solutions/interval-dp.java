class Solution {
    public int countTrue(String exp) {
        long MOD = 1000000007L;
        int n = (exp.length() + 1) / 2;
        long[][] T = new long[n][n];
        long[][] F = new long[n][n];
        for (int i = 0; i < n; i++) {
            if (exp.charAt(2 * i) == 'T') T[i][i] = 1; else F[i][i] = 1;
        }
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                for (int k = i; k < j; k++) {
                    long lt = T[i][k], lf = F[i][k], rt = T[k + 1][j], rf = F[k + 1][j];
                    long total = (lt + lf) % MOD * ((rt + rf) % MOD) % MOD;
                    char op = exp.charAt(2 * k + 1);
                    long t;
                    if (op == '&') t = lt * rt % MOD;
                    else if (op == '|') t = (total - lf * rf % MOD + MOD) % MOD;
                    else t = (lt * rf % MOD + lf * rt % MOD) % MOD;
                    T[i][j] = (T[i][j] + t) % MOD;
                    F[i][j] = (F[i][j] + total - t + MOD) % MOD;
                }
            }
        }
        return (int) T[0][n - 1];
    }
}
