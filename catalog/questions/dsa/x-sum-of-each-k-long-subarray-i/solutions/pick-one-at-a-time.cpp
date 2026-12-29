#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findXSum(vector<int>& nums, int k, int x) {
        vector<int> answer;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            vector<int> window(nums.begin() + start, nums.begin() + start + k);
            vector<int> kept;
            int total = 0;
            for (int pick = 0; pick < x; pick++) {
                vector<int> copies(k, 0);
                int best = 0;
                int most = 0;
                for (int i = 0; i < k; i++) {
                    if (find(kept.begin(), kept.end(), window[i]) != kept.end()) {
                        continue;
                    }
                    for (int other : window) {
                        if (other == window[i]) {
                            copies[i]++;
                        }
                    }
                    // More copies win; on a tie, the bigger value wins.
                    if (copies[i] > most || (copies[i] == most && window[i] > best)) {
                        best = window[i];
                        most = copies[i];
                    }
                }
                if (most == 0) {
                    break;  // every value is kept already
                }
                kept.push_back(best);
                total += best * most;
            }
            answer.push_back(total);
        }
        return answer;
    }
};
