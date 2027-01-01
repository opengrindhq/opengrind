#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDivScore(vector<int>& nums, vector<int>& divisors) {
        vector<int> scores;
        for (int d : divisors) {
            int score = 0;
            for (int x : nums) {
                int remainder = x % d;
                if (remainder == 0) {
                    score++;
                }
            }
            scores.push_back(score);
        }
        int top = *max_element(scores.begin(), scores.end());
        int bestDiv = -1;
        for (size_t i = 0; i < divisors.size(); i++) {
            // Among the divisors with the top score, keep the smallest.
            if (scores[i] == top && (bestDiv == -1 || divisors[i] < bestDiv)) {
                bestDiv = divisors[i];
            }
        }
        return bestDiv;
    }
};
