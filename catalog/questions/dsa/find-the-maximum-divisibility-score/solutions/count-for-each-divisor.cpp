#include <vector>
using namespace std;

class Solution {
public:
    int maxDivScore(vector<int>& nums, vector<int>& divisors) {
        int bestDiv = -1, bestScore = -1;
        for (int d : divisors) {
            int score = 0;
            for (int x : nums) {
                if (x % d == 0) {
                    score++;
                }
            }
            // A higher score wins; on a tie the smaller divisor wins.
            if (score > bestScore || (score == bestScore && d < bestDiv)) {
                bestDiv = d;
                bestScore = score;
            }
        }
        return bestDiv;
    }
};
