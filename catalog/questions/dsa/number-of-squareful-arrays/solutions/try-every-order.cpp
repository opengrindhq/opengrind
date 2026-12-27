#include <algorithm>
#include <cmath>
#include <map>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int numSquarefulPerms(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        vector<int> order(n), row(n);
        iota(order.begin(), order.end(), 0);
        do {
            for (int at = 0; at < n; at++) row[at] = nums[order[at]];
            bool squareful = true;
            for (int at = 0; at + 1 < n; at++) {
                long long s = (long long)row[at] + row[at + 1];
                long long root = llround(sqrt((double)s));
                if (root * root != s) {
                    squareful = false;
                    break;
                }
            }
            if (squareful) total++;
        } while (next_permutation(order.begin(), order.end()));
        long long answer = total;
        map<int, int> counts;
        for (int x : nums) counts[x]++;
        for (auto& entry : counts) {
            for (int f = 2; f <= entry.second; f++) answer /= f;
        }
        return (int)answer;
    }
};
