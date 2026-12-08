#include <cstdlib>
#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int closestToTarget(vector<int>& arr, int target) {
        int best = abs(arr[0] - target);
        vector<int> endingHere;
        for (int x : arr) {
            vector<int> next;
            for (int v : endingHere) next.push_back(v & x);
            next.push_back(x);
            sort(next.begin(), next.end());
            next.erase(unique(next.begin(), next.end()), next.end());
            endingHere = next;
            for (int v : endingHere) best = min(best, abs(v - target));
        }
        return best;
    }
};
