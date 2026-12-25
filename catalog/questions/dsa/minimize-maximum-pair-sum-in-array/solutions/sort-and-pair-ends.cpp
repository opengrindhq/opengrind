#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minPairSum(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int n = ordered.size();
        int half = n / 2;
        int best = 0;
        for (int i = 0; i < half; i++) {
            int j = n - 1 - i;
            int smaller = ordered[i];
            int larger = ordered[j];
            int score = smaller + larger;
            // The answer is the largest score, which may come from any pair.
            best = max(best, score);
        }
        return best;
    }
};
