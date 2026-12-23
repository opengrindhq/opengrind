#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        return best(nums, 1);
    }

private:
    // The most the numbers still left can earn, when the next turn is `turn`.
    int best(const vector<int>& remaining, int turn) {
        int size = remaining.size();
        int top = 0;
        for (int i = 0; i < size; i++) {
            for (int j = i + 1; j < size; j++) {
                int x = remaining[i], y = remaining[j];
                vector<int> rest;
                for (int k = 0; k < size; k++) {
                    if (k != i && k != j) rest.push_back(remaining[k]);
                }
                int common = gcd(x, y);
                int gain = turn * common;
                int later = best(rest, turn + 1);  // what the turns after this one earn
                int score = gain + later;
                top = max(top, score);
            }
        }
        return top;
    }
};
