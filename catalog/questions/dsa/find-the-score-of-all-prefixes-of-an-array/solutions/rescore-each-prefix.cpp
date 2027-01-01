#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findPrefixScore(vector<int>& nums) {
        vector<long long> answer;
        for (int end = 0; end < (int)nums.size(); end++) {
            long long largest = 0;
            vector<long long> converted;  // the conversion array of this prefix, built from the start
            for (int i = 0; i <= end; i++) {
                largest = max(largest, (long long)nums[i]);
                converted.push_back(nums[i] + largest);
            }
            long long total = 0;
            for (long long value : converted) total += value;
            answer.push_back(total);
        }
        return answer;
    }
};
