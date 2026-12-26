#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumValueSum(vector<int>& nums, int k, vector<vector<int>>& edges) {
        long long total = 0;
        int gains = 0;
        long long cheapestChange = -1;
        for (int x : nums) {
            int y = x ^ k;
            total += max(x, y);
            if (y > x) {
                gains++;
            }
            long long change = llabs((long long)y - x);
            if (cheapestChange < 0 || change < cheapestChange) {
                cheapestChange = change;
            }
        }
        if (gains % 2 == 0) {
            return total;
        }
        // One node has to take its smaller value; the smallest gap costs the least.
        long long answer = total - cheapestChange;
        return answer;
    }
};
