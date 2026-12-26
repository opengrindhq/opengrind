#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> checkArithmeticSubarrays(vector<int>& nums, vector<int>& l, vector<int>& r) {
        vector<bool> answer;
        for (size_t q = 0; q < l.size(); q++) {
            vector<int> part(nums.begin() + l[q], nums.begin() + r[q] + 1);
            sort(part.begin(), part.end());
            int first = part[1] - part[0];
            bool ok = true;
            for (size_t i = 0; i + 1 < part.size(); i++) {
                int left = part[i], right = part[i + 1];
                int gap = right - left;
                if (gap != first) {
                    ok = false;
                    break;
                }
            }
            answer.push_back(ok);
        }
        return answer;
    }
};
