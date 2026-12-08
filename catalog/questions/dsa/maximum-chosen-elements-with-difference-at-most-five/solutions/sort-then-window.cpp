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
            while (values[right] - values[left] > 5) left++;
            best = max(best, right - left + 1);
        }
        return best;
    }
};
