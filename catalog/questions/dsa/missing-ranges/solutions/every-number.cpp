#include <optional>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findMissingRanges(vector<int>& nums, int lower, int upper) {
        unordered_set<int> present(nums.begin(), nums.end());
        vector<vector<int>> out;
        optional<int> start;
        for (int x = lower; x <= upper; x++) {
            if (present.count(x)) {
                if (start) {
                    out.push_back({*start, x - 1});
                    start.reset();
                }
            } else if (!start) {
                start = x;
            }
        }
        if (start) out.push_back({*start, upper});
        return out;
    }
};
