#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumEnergy(vector<int>& energy, int k) {
        int n = energy.size();
        int best = INT_MIN;
        for (int start = 0; start < n; ++start) {
            int total = 0;
            for (int pos = start; pos < n; pos += k) {
                total += energy[pos];
            }
            best = max(best, total);
        }
        return best;
    }
};
