#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingGroups(vector<int>& usageLimits) {
        int best = 0;
        for (int count = 1; count <= (int)usageLimits.size(); count++) {
            vector<int> left(usageLimits);  // uses each number still has
            vector<vector<int>> built;
            for (int size = count; size > 0; size--) {  // the longest group first
                vector<int> ready;
                for (int number = 0; number < (int)left.size(); number++) {
                    if (left[number] > 0) ready.push_back(number);
                }
                if ((int)ready.size() < size) break;
                stable_sort(ready.begin(), ready.end(), [&](int a, int b) { return left[a] > left[b]; });  // most uses left first
                vector<int> group(ready.begin(), ready.begin() + size);
                for (int number : group) left[number]--;
                built.push_back(group);
            }
            if ((int)built.size() < count) break;
            best = count;
        }
        return best;
    }
};
