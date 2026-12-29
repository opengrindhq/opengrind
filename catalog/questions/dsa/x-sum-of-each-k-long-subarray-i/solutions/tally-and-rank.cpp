#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findXSum(vector<int>& nums, int k, int x) {
        vector<int> answer;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            unordered_map<int, int> counts;
            for (int i = start; i < start + k; i++) {
                int value = nums[i];
                int copies = counts[value] + 1;
                counts[value] = copies;
            }
            vector<int> ranked;
            for (const auto& entry : counts) {
                ranked.push_back(entry.first);
            }
            // Higher count first; on a tie, the bigger value first.
            sort(ranked.begin(), ranked.end(), [&](int a, int b) {
                return counts[a] != counts[b] ? counts[a] > counts[b] : a > b;
            });
            int total = 0;
            for (int i = 0; i < min(x, (int)ranked.size()); i++) {
                int value = ranked[i];
                total += value * counts[value];
            }
            answer.push_back(total);
        }
        return answer;
    }
};
