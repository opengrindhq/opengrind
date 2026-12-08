class Solution {
public:
    int checkRecord(int n) {
        const long long MOD = 1000000007LL;
        long long ways[2][3] = {{1, 0, 0}, {0, 0, 0}};
        for (int day = 0; day < n; day++) {
            long long nxt[2][3] = {{0, 0, 0}, {0, 0, 0}};
            for (int a = 0; a < 2; a++) {
                for (int l = 0; l < 3; l++) {
                    long long v = ways[a][l];
                    nxt[a][0] = (nxt[a][0] + v) % MOD;
                    if (a == 0) nxt[1][0] = (nxt[1][0] + v) % MOD;
                    if (l < 2) nxt[a][l + 1] = (nxt[a][l + 1] + v) % MOD;
                }
            }
            for (int a = 0; a < 2; a++)
                for (int l = 0; l < 3; l++)
                    ways[a][l] = nxt[a][l];
        }
        long long total = 0;
        for (int a = 0; a < 2; a++)
            for (int l = 0; l < 3; l++)
                total = (total + ways[a][l]) % MOD;
        return (int)total;
    }
};
