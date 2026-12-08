#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToReachGoal(string path, int start, int goal, int limit) {
        const long long MOD = 1000000007LL;
        int width = limit + 1;
        vector<long long> count(width, 0);
        count[start] = 1;
        vector<long long> before[2];
        bool seen[2] = {false, false};
        for (char letter : path) {
            int k = letter == 'r' ? 1 : 0;
            int step = letter == 'r' ? 1 : -1;
            vector<long long> gain = shifted(count, step, width);
            if (seen[k]) {
                vector<long long> old = shifted(before[k], step, width);
                for (int p = 0; p < width; p++) gain[p] = (gain[p] - old[p] + MOD) % MOD;
            }
            before[k] = count;
            seen[k] = true;
            for (int p = 0; p < width; p++) count[p] = (count[p] + gain[p]) % MOD;
        }
        return (int)count[goal];
    }

private:
    static vector<long long> shifted(const vector<long long>& values, int step, int width) {
        vector<long long> out(width, 0);
        for (int p = 0; p < width; p++) {
            int q = p + step;
            if (q >= 0 && q < width) out[q] = values[p];
        }
        return out;
    }
};
