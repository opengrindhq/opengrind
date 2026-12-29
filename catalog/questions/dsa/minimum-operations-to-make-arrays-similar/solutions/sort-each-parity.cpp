#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long makeSimilar(vector<int>& nums, vector<int>& target) {
        long long total = 0;
        for (int parity = 0; parity < 2; parity++) {
            vector<int> start = keep(nums, parity);
            vector<int> goal = keep(target, parity);
            sort(start.begin(), start.end());
            sort(goal.begin(), goal.end());
            for (size_t k = 0; k < start.size(); k++) {
                int have = start[k];
                int want = goal[k];
                int gap = abs(have - want);
                total += gap;
            }
        }
        return total / 4;
    }

private:
    static vector<int> keep(const vector<int>& values, int parity) {
        vector<int> kept;
        for (int v : values) {
            if (v % 2 == parity) kept.push_back(v);
        }
        return kept;
    }
};
