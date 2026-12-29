#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int minFinalLength(vector<int>& nums) {
        // Largest first, so the least value is always at the end.
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end(), greater<int>());
        vector<int> values = ordered;
        vector<int> stuck;
        while (values.size() > 1) {
            int least = values.back();
            values.pop_back();
            // Look for a value the least one doesn't divide. If there is none, this picks the largest value.
            size_t pick = 0;
            for (size_t k = 1; k < values.size(); k++) {
                if (values[k] % least > values[pick] % least) pick = k;
            }
            int other = values[pick];
            values.erase(values.begin() + pick);
            // Dividing a multiple by the least value gives zero, so divide the other way round.
            int top = other % least != 0 ? other : least;
            int bottom = other % least != 0 ? least : other;
            int rest = top % bottom;
            if (rest != 0) values.push_back(rest);
            else stuck.push_back(rest);
        }
        return (int)(values.size() + stuck.size());
    }
};
