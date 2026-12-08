#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    long long maximumStrength(vector<int>& nums, int k) {
        const long long NEG = LLONG_MIN / 4;
        vector<long long> finished(k + 1, NEG), openNow(k + 1, NEG);
        finished[0] = 0;
        for (int x : nums) {
            for (int j = k; j >= 1; j--) {
                long long weight = (j % 2 == 1) ? (k - j + 1) : -(k - j + 1);
                long long start = max(openNow[j], finished[j - 1]);
                if (start > NEG) openNow[j] = start + weight * x;
                finished[j] = max(finished[j], openNow[j]);
            }
        }
        return finished[k];
    }
};
