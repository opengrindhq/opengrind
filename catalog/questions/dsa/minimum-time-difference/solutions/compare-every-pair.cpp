#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinDifference(vector<string>& timePoints) {
        vector<int> minutes;
        for (const string& t : timePoints) {
            minutes.push_back(stoi(t.substr(0, 2)) * 60 + stoi(t.substr(3)));
        }
        int n = (int)minutes.size();
        int best = 1440;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int direct = abs(minutes[i] - minutes[j]);
                // The other way round the clock crosses midnight.
                int around = 1440 - direct;
                int gap = min(direct, around);
                best = min(best, gap);
            }
        }
        return best;
    }
};
