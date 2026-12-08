#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int leastInterval(vector<char>& tasks, int n) {
        vector<int> counts(26, 0);
        for (char t : tasks) {
            counts[t - 'A']++;
        }
        int most = *max_element(counts.begin(), counts.end());
        // Letters that tie for the most jobs all need an interval in the last row.
        int tied = 0;
        for (int c : counts) {
            if (c == most) tied++;
        }
        return max((int)tasks.size(), (most - 1) * (n + 1) + tied);
    }
};
