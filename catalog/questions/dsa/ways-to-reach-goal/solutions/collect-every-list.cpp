#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToReachGoal(string path, int start, int goal, int limit) {
        const long long MOD = 1000000007LL;
        int width = limit + 1;
        vector<unordered_set<string>> lists(width);  // lists[p]: every distinct move list that ends on spot p
        lists[start].insert("");  // the empty move list
        for (char letter : path) {
            int step = letter == 'r' ? 1 : -1;
            vector<unordered_set<string>> made(width);
            for (int p = 0; p < width; p++) {
                int q = p + step;
                if (q < 0 || q >= width) continue;  // a list that steps off the line is dropped
                for (const string& moves : lists[p]) made[q].insert(moves + letter);
            }
            // a set keeps one copy of a list made twice
            for (int p = 0; p < width; p++) lists[p].insert(made[p].begin(), made[p].end());
        }
        return (int)((long long)lists[goal].size() % MOD);
    }
};
