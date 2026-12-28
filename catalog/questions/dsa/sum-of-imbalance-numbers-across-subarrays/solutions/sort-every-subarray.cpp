#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumImbalanceNumbers(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                vector<int> ordered(nums.begin() + start, nums.begin() + end + 1);
                sort(ordered.begin(), ordered.end());
                int gaps = 0;
                for (int i = 1; i < (int)ordered.size(); i++) {
                    int jump = ordered[i] - ordered[i - 1];
                    if (jump > 1) gaps++;
                }
                total += gaps;
            }
        }
        return (int)total;
    }
};
