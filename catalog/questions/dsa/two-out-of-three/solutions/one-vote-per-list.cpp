#include <map>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> twoOutOfThree(vector<int>& nums1, vector<int>& nums2, vector<int>& nums3) {
        map<int, int> tally;
        for (vector<int>* lst : {&nums1, &nums2, &nums3}) {
            set<int> distinct(lst->begin(), lst->end());
            for (int x : distinct) tally[x]++;
        }
        vector<int> result;
        for (auto& entry : tally) {
            if (entry.second >= 2) result.push_back(entry.first);
        }
        return result;
    }
};
