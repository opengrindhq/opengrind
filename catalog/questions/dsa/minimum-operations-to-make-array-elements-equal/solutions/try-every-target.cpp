#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& arr) {
        int best = (int)arr.size();
        unordered_set<int> targets(arr.begin(), arr.end());
        for (int target : targets) {
            // One operation for each element that is not the target yet.
            int cost = 0;
            for (int x : arr) {
                if (x != target) cost++;
            }
            best = min(best, cost);
        }
        return best;
    }
};
