#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        vector<int> sorted = nums;
        sort(sorted.begin(), sorted.end(), greater<int>());
        long long total = 0;
        int score = 0;
        for (int x : sorted) {
            total += x;
            if (total > 0) score++;
        }
        return score;
    }
};
