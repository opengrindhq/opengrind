#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSelectedElements(vector<int>& nums) {
        sort(nums.begin(), nums.end());
        // best[v] is the longest run of picked final values that ends exactly at v.
        vector<int> best(nums.back() + 2, 0);
        for (int value : nums) {
            int keep = 1 + best[value - 1];
            int bump = 1 + best[value];
            best[value] = max(best[value], keep);
            best[value + 1] = max(best[value + 1], bump);
        }
        return *max_element(best.begin(), best.end());
    }
};
