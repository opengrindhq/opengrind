#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteSubarrays(vector<int>& nums) {
        int n = nums.size();
        int need = unordered_set<int>(nums.begin(), nums.end()).size();
        unordered_map<int, int> counts;
        long long total = 0;
        int end = 0;
        for (int start = 0; start < n; start++) {
            while (end < n && (int)counts.size() < need) {
                counts[nums[end]]++;
                end++;
            }
            if ((int)counts.size() < need) break;
            total += n - end + 1;
            if (--counts[nums[start]] == 0) counts.erase(nums[start]);
        }
        return (int)total;
    }
};
