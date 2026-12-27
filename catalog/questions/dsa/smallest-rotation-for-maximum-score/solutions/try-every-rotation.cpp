#include <vector>
using namespace std;

class Solution {
public:
    int bestRotation(vector<int>& nums) {
        int n = nums.size();
        int bestK = 0, bestScore = -1;
        for (int k = 0; k < n; k++) {
            vector<int> rotated(nums.begin() + k, nums.end());
            rotated.insert(rotated.end(), nums.begin(), nums.begin() + k);
            int score = 0;
            for (int pos = 0; pos < n; pos++) {
                int value = rotated[pos];
                if (value <= pos) score++;
            }
            // Only a higher score replaces the best, so a tie keeps the smaller rotation.
            if (score > bestScore) {
                bestK = k;
                bestScore = score;
            }
        }
        return bestK;
    }
};
