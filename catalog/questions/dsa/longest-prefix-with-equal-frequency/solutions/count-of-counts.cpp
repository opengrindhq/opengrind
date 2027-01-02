#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestEqualPrefix(vector<int>& nums) {
        unordered_map<int, int> count, byCount;
        int top = 0;
        int best = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int size = i + 1;
            int c = count[nums[i]];
            if (c) byCount[c]--;
            count[nums[i]] = c + 1;
            byCount[c + 1]++;
            top = max(top, c + 1);
            int lone = byCount[1];
            int atTop = byCount[top];
            int under = top - 1;
            int below = under > 0 ? byCount[under] : 0;
            long long withLone = 1 + (long long)atTop * top;      // one value once, the rest at the top count
            long long withTop = top + (long long)below * under;   // one value at the top count, the rest one below
            // drop: the count of the value that gives up a copy, 0 when none can
            int drop = 0;
            if (top == 1 || (lone == 1 && withLone == size)) drop = 1;
            else if (atTop == 1 && withTop == size) drop = top;
            if (drop > 0) best = size;
        }
        return best;
    }
};
