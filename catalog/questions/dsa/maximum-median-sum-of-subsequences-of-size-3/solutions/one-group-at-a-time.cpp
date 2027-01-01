#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxMedianSum(vector<int>& nums) {
        vector<int> waiting = nums;
        long long total = 0;
        int groups = nums.size() / 3;
        for (int g = 0; g < groups; g++) {
            int large = *max_element(waiting.begin(), waiting.end()); // can never be a median, so it is spent as the partner
            waiting.erase(find(waiting.begin(), waiting.end(), large));
            int median = *max_element(waiting.begin(), waiting.end()); // the best median still possible
            waiting.erase(find(waiting.begin(), waiting.end(), median));
            int small = *min_element(waiting.begin(), waiting.end()); // the cheapest number to lose
            waiting.erase(find(waiting.begin(), waiting.end(), small));
            total += median;
        }
        return total;
    }
};
