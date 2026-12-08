#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeDuplicates(vector<int>& nums) {
        vector<int> kept;
        for (int value : nums) {
            if (kept.empty() || kept.back() != value) {
                kept.push_back(value);
            }
        }
        return kept;
    }
};
