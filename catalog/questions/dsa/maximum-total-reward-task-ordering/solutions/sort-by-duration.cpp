#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxTotalReward(vector<int>& durations, vector<int>& deadlines) {
        vector<int> sorted_durations(durations);
        sort(sorted_durations.begin(), sorted_durations.end());
        long long total = 0;
        for (int d : deadlines) total += d;
        long long elapsed = 0;
        for (int d : sorted_durations) {
            elapsed += d;
            total -= elapsed;
        }
        return total;
    }
};
