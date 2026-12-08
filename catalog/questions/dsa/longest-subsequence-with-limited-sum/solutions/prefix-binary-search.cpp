#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    vector<int> answerQueries(vector<int>& nums, vector<int>& queries) {
        vector<int> pref = nums;
        sort(pref.begin(), pref.end());
        for (size_t i = 1; i < pref.size(); ++i) {
            pref[i] += pref[i - 1];
        }
        vector<int> ans;
        ans.reserve(queries.size());
        for (int q : queries) {
            auto it = upper_bound(pref.begin(), pref.end(), q);
            ans.push_back(static_cast<int>(it - pref.begin()));
        }
        return ans;
    }
};
