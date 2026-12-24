#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool sequenceReconstruction(vector<int>& nums, vector<vector<int>>& sequences) {
        int n = (int)nums.size();
        vector<bool> seen(n + 1, false);
        unordered_set<int> pairs;  // every two neighbours inside a list, stored as first * (n + 1) + second
        for (const auto& seq : sequences) {
            for (size_t j = 0; j < seq.size(); j++) {
                seen[seq[j]] = true;
                if (j > 0) pairs.insert(seq[j - 1] * (n + 1) + seq[j]);
            }
        }
        // A value no list mentions is not needed, so a shorter sequence than nums exists.
        for (int value = 1; value <= n; value++) {
            if (!seen[value]) return false;
        }
        for (int i = 0; i + 1 < n; i++) {
            int pair = nums[i] * (n + 1) + nums[i + 1];
            // If it is in no list, no list holds both values, and the two could swap places.
            if (!pairs.count(pair)) return false;
        }
        return true;
    }
};
