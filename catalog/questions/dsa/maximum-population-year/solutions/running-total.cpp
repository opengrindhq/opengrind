#include <vector>
using namespace std;

class Solution {
public:
    int maximumPopulation(vector<vector<int>>& logs) {
        const int start = 1950, end = 2050;
        // A birth adds one person from that year on. A death takes one away from the year they die.
        vector<int> change(end - start + 2, 0);
        for (auto& log : logs) {
            change[log[0] - start]++;
            change[log[1] - start]--;
        }
        int best = -1, bestYear = start, alive = 0;
        for (int offset = 0; offset <= end - start; offset++) {
            alive += change[offset];
            if (alive > best) {
                best = alive;
                bestYear = start + offset;
            }
        }
        return bestYear;
    }
};
