#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGap(vector<int>& values, int k) {
        int n = values.size();
        int kept = n - k;  // how many values stay
        vector<int> gaps(n - 1);
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        int best = INT_MAX;
        for (int start = 0; start <= k; start++) {
            int end = start + kept - 1;  // keep values[start..end]
            int largest = gaps[start];
            for (int i = start + 1; i < end; i++) largest = max(largest, gaps[i]);
            best = min(best, largest);
        }
        return best;
    }
};
