#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToReachGoal(string path, int start, int goal, int limit) {
        const long long MOD = 1000000007LL;
        int width = limit + 1;
        vector<long long> count(width, 0);  // count[p]: distinct move lists so far that end on spot p
        count[start] = 1;  // the empty move list
        // per letter: the counts just before it was last read
        vector<vector<long long>> before(2, vector<long long>(width, 0));
        for (char letter : path) {
            int k = letter == 'r' ? 1 : 0;
            int step = letter == 'r' ? 1 : -1;
            vector<long long> moved = shifted(count, step, width);  // every list so far, with this letter on the end
            vector<long long>& earlier = before[k];
            vector<long long> repeats = shifted(earlier, step, width);  // the ones this letter already made last time
            before[k] = count;
            for (int p = 0; p < width; p++) {
                long long fresh = (moved[p] - repeats[p] + MOD) % MOD;
                count[p] = (count[p] + fresh) % MOD;
            }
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
