#include <vector>
using namespace std;

class Solution {
    // A copy of every pick, each with position i added at the end.
    vector<vector<int>> take(const vector<vector<int>>& picks, int i) {
        vector<vector<int>> taken = picks;
        for (auto& pick : taken) pick.push_back(i);
        return taken;
    }

    void addAll(vector<vector<int>>& picks, const vector<vector<int>>& more) {
        picks.insert(picks.end(), more.begin(), more.end());
    }

public:
    int countSpecialSubsequences(vector<int>& nums) {
        const int MOD = 1000000007;
        // Each pick is a list of positions. zeros: picks of only 0s; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
        vector<vector<int>> zeros, ones, twos;
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            if (x == 0) {
                vector<vector<int>> longer = take(zeros, i);
                vector<vector<int>> started = {vector<int>{i}};
                addAll(zeros, longer);
                addAll(zeros, started);
            } else if (x == 1) {
                vector<vector<int>> longer = take(ones, i);
                vector<vector<int>> started = take(zeros, i);
                addAll(ones, longer);
                addAll(ones, started);
            } else {
                vector<vector<int>> longer = take(twos, i);
                vector<vector<int>> started = take(ones, i);
                addAll(twos, longer);
                addAll(twos, started);
            }
        }
        return (int)(twos.size() % MOD);
    }
};
