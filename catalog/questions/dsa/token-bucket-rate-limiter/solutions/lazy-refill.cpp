#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allowRequests(int capacity, int refillPerSecond, vector<int>& timestamps) {
        // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
        long long limit = (long long)capacity * 1000;
        int last = 0;
        long long tokens = limit;
        vector<bool> answers;
        for (int t : timestamps) {
            int gap = t - last;
            last = t;
            long long earned = (long long)gap * refillPerSecond;
            long long level = min(limit, tokens + earned);
            tokens = level;
            if (level >= 1000) {
                tokens -= 1000;
                answers.push_back(true);
            } else {
                answers.push_back(false);
            }
        }
        return answers;
    }
};
