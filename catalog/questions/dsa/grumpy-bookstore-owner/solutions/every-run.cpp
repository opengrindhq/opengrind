#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSatisfied(vector<int>& customers, vector<int>& grumpy, int minutes) {
        int n = customers.size();
        int best = 0;
        for (int start = 0; start + minutes <= n; start++) {
            // The run covers minutes start to start + minutes - 1. Score the whole day with it.
            int total = 0;
            for (int i = 0; i < n; i++) {
                if (grumpy[i] == 0 || (start <= i && i < start + minutes)) total += customers[i];
            }
            best = max(best, total);
        }
        return best;
    }
};
