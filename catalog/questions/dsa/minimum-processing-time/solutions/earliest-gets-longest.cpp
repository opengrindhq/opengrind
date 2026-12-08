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
        long long best = 0;
        for (size_t i = 0; i < starts.size(); i++) {
            best = max(best, (long long)starts[i] + longestFirst[4 * i]);
        }
        return (int)best;
    }
};
