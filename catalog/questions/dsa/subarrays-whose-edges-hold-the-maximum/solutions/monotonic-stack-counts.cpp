#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfSubarrays(vector<int>& nums) {
        long long total = 0;
        // Pairs of (value, copies), with values falling from bottom to top.
        vector<pair<int, long long>> stack;
        for (int x : nums) {
            while (!stack.empty() && stack.back().first < x) {
                stack.pop_back();
            }
            if (!stack.empty() && stack.back().first == x) {
                total += stack.back().second;
                stack.back().second++;
            } else {
                stack.push_back({x, 1});
            }
            total++;
        }
        return total;
    }
};
