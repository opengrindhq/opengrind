#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    bool mergeTriplets(vector<vector<int>>& triplets, vector<int>& target) {
        // A move never lowers a number, so a triplet above the target in any spot can never be used.
        vector<vector<int>> fits;
        for (auto& t : triplets) {
            if (t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]) fits.push_back(t);
        }
        bool answer = false;
        for (auto& start : fits) {
            vector<int> best = start;
            for (auto& other : fits) {
                for (int s = 0; s < 3; s++) best[s] = max(best[s], other[s]);
            }
            if (best == target) answer = true;
        }
        return answer;
    }
};
