#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countWinningSequences(string s) {
        const int MOD = 1000000007;
        int n = s.size();
        int width = 2 * n + 1, mid = n;  // column mid + d holds lead d
        // now[b][mid + d]: Bob's plays so far that end in move b with lead d
        vector<vector<int>> now(3, vector<int>(width, 0));
        for (int b = 0; b < 3; b++) now[b][mid + gain(b, code(s[0]))] = 1;
        for (int r = 1; r < n; r++) {
            int alice = code(s[r]);
            vector<vector<int>> before = now;
            now.assign(3, vector<int>(width, 0));
            for (int b = 0; b < 3; b++) {
                // Bob's move before this one was either of the other two, never b.
                int one = (b + 1) % 3, two = (b + 2) % 3;
                int g = gain(b, alice);
                for (int j = 0; j < width; j++) {
                    int t = j + g;
                    if (t >= 0 && t < width) now[b][t] = (int)(((long long)before[one][j] + before[two][j]) % MOD);
                }
            }
        }
        long long wins = 0;
        for (int b = 0; b < 3; b++)
            for (int j = mid + 1; j < width; j++) wins += now[b][j];
        return (int)(wins % MOD);
    }

private:
    // Each move beats the one before it, going round.
    static int code(char c) { return c == 'F' ? 0 : (c == 'W' ? 1 : 2); }
    static int gain(int bob, int alice) {
        int d = (bob - alice + 3) % 3;
        return d == 1 ? 1 : (d == 2 ? -1 : 0);
    }
};
