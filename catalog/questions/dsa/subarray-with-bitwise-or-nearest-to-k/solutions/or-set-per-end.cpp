#include <algorithm>
#include <cstdlib>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDifference(vector<int>& nums, int k) {
        int best = INT_MAX;
        vector<int> ors;  // distinct ORs of the parts ending here, shortest part first
        for (int x : nums) {
            vector<int> next = {x};
            for (int v : ors) {
                int w = v | x;
                if (w != next.back()) {
                    next.push_back(w);
                }
            }
            ors = next;
            for (int w : ors) {
                best = min(best, abs(k - w));
            }
        }
        return best;
    }
};
