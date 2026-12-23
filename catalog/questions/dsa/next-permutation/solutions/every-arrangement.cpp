#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    void build(const vector<int>& front, const vector<int>& rest, vector<vector<int>>& made) {
        if (rest.empty()) {
            made.push_back(front);
            return;
        }
        for (size_t k = 0; k < rest.size(); k++) {
            vector<int> longer = front;
            longer.push_back(rest[k]);
            vector<int> others = rest;
            others.erase(others.begin() + k);
            build(longer, others, made);
        }
    }

public:
    void nextPermutation(vector<int>& nums) {
        vector<vector<int>> made;
        build({}, nums, made);
        vector<int> best;  // empty until a larger arrangement is found
        for (const vector<int>& arrangement : made) {
            if (arrangement > nums && (best.empty() || arrangement < best)) {
                best = arrangement;
            }
        }
        if (!best.empty()) {
            nums = best;
        } else {
            sort(nums.begin(), nums.end());
        }
    }
};
