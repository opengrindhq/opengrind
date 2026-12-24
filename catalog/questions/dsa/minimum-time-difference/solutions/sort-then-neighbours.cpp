#include <algorithm>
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
        sort(minutes.begin(), minutes.end());
        // The gap across midnight, from the last time of the day back to the first.
        int wrap = minutes.front() + 1440 - minutes.back();
        int best = wrap;
        for (int i = 1; i < (int)minutes.size(); i++) {
            int previous = minutes[i - 1];
            int current = minutes[i];
            int gap = current - previous;
            best = min(best, gap);
        }
        return best;
    }
};
