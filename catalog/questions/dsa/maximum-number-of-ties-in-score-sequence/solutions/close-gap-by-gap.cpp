#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTies(vector<int>& a, vector<int>& b) {
        int ties = 0;
        int last = -1;
        int prevA = 0, prevB = 0;
        for (size_t i = 0; i < a.size(); i++) {
            int low = max(max(prevA, prevB), last + 1);
            int high = min(a[i], b[i]);
            if (high >= low) {
                ties += high - low + 1;
                last = high;
            }
            prevA = a[i];
            prevB = b[i];
        }
        return ties;
    }
};
