#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxScoreIndices(vector<int>& nums) {
        int n = nums.size();
        int onesRight = 0;  // ones in the right part; every element starts there
        for (int v : nums) onesRight += v;
        int zerosLeft = 0;  // zeros in the left part, which starts empty
        int best = -1;
        vector<int> splits;
        for (int i = 0; i <= n; i++) {
            int score = zerosLeft + onesRight;
            if (score > best) {
                best = score;
                splits.assign(1, i);
            } else if (score == best) {
                splits.push_back(i);
            }
            if (i < n) {
                if (nums[i] == 0) {
                    zerosLeft++;
                } else {
                    onesRight--;
                }
            }
        }
        return splits;
    }
};
