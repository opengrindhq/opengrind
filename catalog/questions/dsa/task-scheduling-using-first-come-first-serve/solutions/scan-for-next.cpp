#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> completionTimes(vector<int>& starts, vector<int>& durations) {
        int n = starts.size();
        vector<bool> done(n, false);
        vector<int> finish(n);
        int freeAt = 0;  // when the processor can take another task
        for (int pick = 0; pick < n; pick++) {
            int first = -1;
            for (int i = 0; i < n; i++) {
                // A strict < keeps the task listed first when two arrive together.
                if (!done[i] && (first == -1 || starts[i] < starts[first])) first = i;
            }
            done[first] = true;
            int begin = max(freeAt, starts[first]);
            freeAt = begin + durations[first];
            finish[first] = freeAt;
        }
        return finish;
    }
};
