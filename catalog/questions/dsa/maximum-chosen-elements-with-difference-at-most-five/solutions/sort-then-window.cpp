#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxChosen(vector<int>& heights) {
        vector<int> values(heights);
        sort(values.begin(), values.end());
        int best = 0, left = 0;
        for (int right = 0; right < (int)values.size(); right++) {
            // Drop the values more than 5 below the newest one.
            int lowest = values[right] - 5;
            while (values[left] < lowest) left++;
            int kept = right - left + 1;
            best = max(best, kept);
        }
        return best;
    }
};
