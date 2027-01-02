#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    static constexpr int INF = 1000000000;
    int size = 0;
    vector<vector<int>> groups;

    // The least total over every way to deal out nums from i on, with the values before it already in groups.
    int deal(const vector<int>& nums, int i) {
        if (i == (int)nums.size()) {
            int total = 0;
            for (const auto& group : groups)
                total += *max_element(group.begin(), group.end()) - *min_element(group.begin(), group.end());
            return total;
        }
        int least = INF;
        for (auto& group : groups) {
            if ((int)group.size() == size) continue;
            if (find(group.begin(), group.end(), nums[i]) != group.end()) continue;
            group.push_back(nums[i]);
            least = min(least, deal(nums, i + 1));
            group.pop_back();
        }
        return least;
    }

public:
    int minimumIncompatibility(vector<int>& nums, int k) {
        size = nums.size() / k;
        groups.assign(k, {});
        int answer = deal(nums, 0);
        return answer >= INF ? -1 : answer;
    }
};
