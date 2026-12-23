#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> permute(vector<int>& nums) {
        vector<vector<int>> perms = {{}};
        for (int value : nums) {
            vector<vector<int>> grown;
            for (const vector<int>& perm : perms) {
                for (size_t slot = 0; slot <= perm.size(); slot++) {
                    vector<int> longer = perm;
                    longer.insert(longer.begin() + slot, value);
                    grown.push_back(longer);
                }
            }
            perms = grown;
        }
        return perms;
    }
};
