#include <vector>
using namespace std;

class Solution {
public:
    int numPairsDivisibleBy60(vector<int>& time) {
        int n = time.size();
        int total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int combined = time[i] + time[j];
                int over = combined % 60;  // seconds past the last whole minute
                if (over == 0) total++;
            }
        }
        return total;
    }
};
