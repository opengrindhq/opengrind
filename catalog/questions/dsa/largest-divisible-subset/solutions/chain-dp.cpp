#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestDivisibleSubset(vector<int>& nums) {
        vector<int> sorted = nums;
        sort(sorted.begin(), sorted.end());
        int n = sorted.size();
        vector<int> size(n, 1), prev(n, -1);
        int best = 0;
        for (int i = 0; i < n; i++) {
            // A smaller value can only divide a larger one, so only earlier values are candidates.
            for (int j = 0; j < i; j++) {
                if (sorted[i] % sorted[j] == 0 && size[j] + 1 > size[i]) {
                    size[i] = size[j] + 1;
                    prev[i] = j;
                }
            }
            if (size[i] > size[best]) best = i;
        }
        vector<int> chain;
        for (int i = best; i != -1; i = prev[i]) {
            chain.push_back(sorted[i]);
        }
        reverse(chain.begin(), chain.end());
        return chain;
    }
};
