#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualPrefix(vector<int>& nums) {
        unordered_map<int, long long> count, byCount;
        long long top = 0;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            long long c = count[nums[i]];
            if (c) byCount[c]--;
            count[nums[i]] = c + 1;
            byCount[c + 1]++;
            top = max(top, c + 1);
            long long n = i + 1;
            bool good = top == 1
                || (byCount[1] == 1 && byCount[top] * top == n - 1)
                || (byCount[top] == 1 && byCount[top - 1] * (top - 1) + top == n);
            if (good) best = n;
        }
        return best;
    }
};
