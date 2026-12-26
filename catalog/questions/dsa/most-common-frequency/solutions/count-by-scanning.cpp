#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int mostCommonFrequency(vector<int>& nums) {
        set<int> values(nums.begin(), nums.end());
        vector<int> freqs;
        // Scan the whole list once for each distinct value.
        for (int v : values) freqs.push_back((int)count(nums.begin(), nums.end(), v));
        int bestF = 0, bestCount = 0;
        // A set keeps its items sorted, so the smallest count comes first.
        set<int> ordered(freqs.begin(), freqs.end());
        for (int f : ordered) {
            int c = (int)count(freqs.begin(), freqs.end(), f);
            if (c > bestCount) {
                bestF = f;
                bestCount = c;
            }
        }
        return bestF;
    }
};
