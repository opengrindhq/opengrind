#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int closestToTarget(vector<int>& arr, int target) {
        int best = abs(arr[0] - target);
        // The different ANDs of the ranges that end at the current position.
        vector<int> endingHere;
        for (int x : arr) {
            vector<int> candidates;
            for (int v : endingHere) candidates.push_back(v & x);  // every earlier range, longer by x
            candidates.push_back(x);                               // and x as a range of its own
            sort(candidates.begin(), candidates.end());
            candidates.erase(unique(candidates.begin(), candidates.end()), candidates.end());
            endingHere = candidates;
            vector<int> gaps;
            for (int v : endingHere) gaps.push_back(abs(v - target));
            best = min(best, *min_element(gaps.begin(), gaps.end()));
        }
        return best;
    }
};
