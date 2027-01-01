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
            vector<int> matches;
            for (int k = 0; k < n; k++) {
                bool onSide = goLeft ? k < p : k > p;
                if (onSide && a[k] == target) matches.push_back(k);
            }
            if (matches.empty()) return a;
            // Matches are in index order, so the nearest is last on the left and first on the right.
            int found = goLeft ? matches.back() : matches.front();
            int raised = value + x;
            a[p] = raised;
            p = found;
            goLeft = !goLeft;
        }
    }
};
