#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findTriplets(vector<int>& nums) {
        set<int> distinct(nums.begin(), nums.end());
        vector<int> vals(distinct.begin(), distinct.end());
        vector<vector<int>> result;
        for (int k = 0; k < (int)vals.size(); k++) {
            long long c2 = (long long)vals[k] * vals[k];
            int i = 0, j = k - 1;
            while (i < j) {
                long long s = (long long)vals[i] * vals[i] + (long long)vals[j] * vals[j];
                if (s == c2) {
                    result.push_back({vals[i], vals[j], vals[k]});
                    i++;
                    j--;
                } else if (s < c2) {
                    i++;
                } else {
                    j--;
                }
            }
        }
        return result;
    }
};
