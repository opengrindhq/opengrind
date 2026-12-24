#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool uniqueOccurrences(vector<int>& arr) {
        vector<int> ordered = arr;  // a sorted copy: equal values end up side by side
        sort(ordered.begin(), ordered.end());
        vector<int> counts;
        int run = 0;
        int n = ordered.size();
        for (int i = 0; i < n; i++) {
            int value = ordered[i];
            run++;
            // The run is over at the end of the copy, or when the next value differs.
            if (i + 1 == n || ordered[i + 1] != value) {
                counts.push_back(run);
                run = 0;
            }
        }
        return unordered_set<int>(counts.begin(), counts.end()).size() == counts.size();
    }
};
