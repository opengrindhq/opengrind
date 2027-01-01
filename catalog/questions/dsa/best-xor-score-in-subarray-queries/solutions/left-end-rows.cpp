#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumSubarrayXor(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        // Group the queries by their left end, so one pass from the right answers them all.
        vector<vector<pair<int, int>>> asked(n);
        for (int i = 0; i < (int)queries.size(); i++) {
            asked[queries[i][0]].push_back(make_pair(queries[i][1], i));
        }
        vector<int> answer(queries.size(), 0);
        vector<int> scoreBelow(n, 0), bestBelow(n, 0);
        for (int lo = n - 1; lo >= 0; lo--) {
            vector<int> score(n, 0), best(n, 0);
            score[lo] = nums[lo];
            for (int hi = lo + 1; hi < n; hi++) {
                int withoutLast = score[hi - 1];
                int withoutFirst = scoreBelow[hi];
                score[hi] = withoutLast ^ withoutFirst;
            }
            int startsHere = 0;  // the best score of a subarray that starts at lo and ends by hi
            for (int hi = lo; hi < n; hi++) {
                startsHere = max(startsHere, score[hi]);
                int startsLater = bestBelow[hi];
                best[hi] = max(startsHere, startsLater);
            }
            for (size_t k = 0; k < asked[lo].size(); k++) {
                answer[asked[lo][k].second] = best[asked[lo][k].first];
            }
            scoreBelow = score;
            bestBelow = best;
        }
        return answer;
    }
};
