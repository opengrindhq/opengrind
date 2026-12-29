#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int minProcessingTime(vector<int>& processorTime, vector<int>& tasks) {
        vector<int> starts = processorTime;
        vector<int> longestFirst = tasks;
        sort(starts.begin(), starts.end());
        sort(longestFirst.begin(), longestFirst.end(), greater<int>());
        // A finish time is at most 2,000,000,000, which still fits in an int.
        int latest = 0;
        for (size_t i = 0; i < starts.size(); i++) {
            int freeAt = starts[i];
            // Each processor's group is the next four tasks, and the first of them is its longest.
            size_t first = 4 * i;
            int longest = longestFirst[first];
            int finish = freeAt + longest;
            latest = max(latest, finish);
        }
        return latest;
    }
};
