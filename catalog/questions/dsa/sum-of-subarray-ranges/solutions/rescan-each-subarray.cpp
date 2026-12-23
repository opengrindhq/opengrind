#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long subArrayRanges(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                vector<int> piece(nums.begin() + start, nums.begin() + end + 1);
                long long high = *max_element(piece.begin(), piece.end());
                long long gap = high - *min_element(piece.begin(), piece.end());
                total += gap;
            }
        }
        return total;
    }
};
