#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteDayPairs(vector<int>& hours) {
        int pairs = 0;
        int n = hours.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int combined = hours[i] + hours[j];  // at most 2 * 10^9, which fits in an int
                int over = combined % 24;            // hours past the last whole day
                if (over == 0) pairs++;
            }
        }
        return pairs;
    }
};
