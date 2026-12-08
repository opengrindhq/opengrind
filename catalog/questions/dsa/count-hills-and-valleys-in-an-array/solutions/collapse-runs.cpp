#include <vector>
using namespace std;

class Solution {
public:
    int countHillValley(vector<int>& nums) {
        vector<int> runs;
        for (int value : nums) {
            if (runs.empty() || runs.back() != value) {
                runs.push_back(value);
            }
        }
        int count = 0;
        for (size_t i = 1; i + 1 < runs.size(); i++) {
            int left = runs[i - 1], middle = runs[i], right = runs[i + 1];
            if ((middle > left && middle > right) || (middle < left && middle < right)) {
                count++;
            }
        }
        return count;
    }
};
