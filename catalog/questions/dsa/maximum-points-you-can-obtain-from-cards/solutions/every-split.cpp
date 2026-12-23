#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& cardPoints, int k) {
        int n = (int)cardPoints.size();
        int best = 0;
        for (int leftCount = 0; leftCount <= k; leftCount++) {
            int rightCount = k - leftCount;
            int firstRight = n - rightCount;  // the first card taken from the right side
            int score = 0;
            for (int i = 0; i < leftCount; i++) score += cardPoints[i];
            for (int i = 0; i < rightCount; i++) score += cardPoints[firstRight + i];
            best = max(best, score);
        }
        return best;
    }
};
