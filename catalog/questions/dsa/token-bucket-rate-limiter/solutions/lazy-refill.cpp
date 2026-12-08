#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allowRequests(int capacity, int refillPerSecond, vector<int>& timestamps) {
        // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
        long long limit = (long long)capacity * 1000;
        long long tokens = limit;
        long long last = 0;
        vector<bool> answers;
        for (int t : timestamps) {
            tokens = min(limit, tokens + (t - last) * refillPerSecond);
            last = t;
            if (tokens >= 1000) {
                tokens -= 1000;
                answers.push_back(true);
            } else {
                answers.push_back(false);
            }
        }
        return answers;
    }
};
