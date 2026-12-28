#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumRemoval(vector<int>& beans) {
        long long best = 0;
        for (int b : beans) best += b;
        unordered_set<int> targets(beans.begin(), beans.end());
        for (int target : targets) {
            // Bags below the target are emptied; bags above it are trimmed down to it.
            long long emptied = 0, trimmed = 0;
            for (int b : beans) {
                if (b < target) emptied += b;
                else trimmed += b - target;
            }
            long long cost = emptied + trimmed;
            best = min(best, cost);
        }
        return best;
    }
};
