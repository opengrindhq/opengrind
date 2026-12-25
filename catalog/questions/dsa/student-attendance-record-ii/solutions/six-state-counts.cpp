class Solution {
public:
    int checkRecord(int n) {
        const long long MOD = 1000000007LL;
        // now[a][l]: good records so far with a absences (0 or 1) that end in exactly l late days (0, 1 or 2)
        array<array<long long, 3>, 2> now = {};
        now[0][0] = 1;  // before day 1: one empty record
        for (int day = 1; day <= n; day++) {
            array<array<long long, 3>, 2> before = now;
            now = {};
            for (int a = 0; a < 2; a++) {
                for (int l = 0; l < 3; l++) {
                    long long v = before[a][l];
                    now[a][0] = (now[a][0] + v) % MOD;                 // P: ends the late run
                    if (a == 0) now[1][0] = (now[1][0] + v) % MOD;     // A: ends the late run, uses up the one absence
                    if (l < 2) now[a][l + 1] = (now[a][l + 1] + v) % MOD;  // L: makes the late run one longer
                }
            }
        }
        long long total = 0;
        for (const auto& row : now)
            for (long long v : row) total = (total + v) % MOD;
        return (int)total;
    }
};
