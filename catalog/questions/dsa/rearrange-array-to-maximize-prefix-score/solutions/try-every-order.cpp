#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScore(vector<int>& nums) {
        vector<int> order = nums;
        sort(order.begin(), order.end());
        int best = 0;
        do {
            vector<long long> totals;
            long long sum = 0;
            for (int x : order) {
                sum += x;
                totals.push_back(sum);
            }
            int score = 0;
            for (long long total : totals) {
                if (total > 0) score++;
            }
            best = max(best, score);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
