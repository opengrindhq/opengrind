#include <vector>
using namespace std;

class Solution {
public:
    vector<int> alternatingDoublingJumps(vector<int>& arr, int start, int x) {
        vector<int> a = arr;
        int n = a.size();
        int p = start;
        bool goLeft = true;
        while (true) {
            int value = a[p];
            int target = 2 * value;
            int found = -1;
            if (goLeft) {
                for (int k = p - 1; k >= 0; k--) {
                    if (a[k] == target) { found = k; break; }
                }
            } else {
                for (int k = p + 1; k < n; k++) {
                    if (a[k] == target) { found = k; break; }
                }
            }
            if (found < 0) return a;
            int raised = value + x;
            a[p] = raised;
            p = found;
            goLeft = !goLeft;
        }
    }
};
