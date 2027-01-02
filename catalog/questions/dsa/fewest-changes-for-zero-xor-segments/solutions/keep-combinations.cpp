#include <vector>
#include <unordered_map>
#include <algorithm>
using namespace std;

class Solution {
    static constexpr int INF = 1000000000;
    vector<unordered_map<int, int>> groups;
    vector<int> sizes;
    vector<int> later;

    int choose(int j, int made) {
        if (j == (int)groups.size()) return made == 0 ? 0 : INF;
        int size = sizes[j];
        // A value the group doesn't hold can cancel any XOR, so the later groups are free to keep their most common value.
        int best = size + later[j + 1];
        for (auto& [v, c] : groups[j]) {
            int cost = size - c;
            int after = choose(j + 1, made ^ v);
            int total = cost + after;
            best = min(best, total);
        }
        return best;
    }

public:
    int minChanges(vector<int>& nums, int k) {
        groups.assign(k, {});
        sizes.assign(k, 0);
        for (int i = 0; i < (int)nums.size(); i++) {
            groups[i % k][nums[i]]++;
            sizes[i % k]++;
        }
        // later[j] is what groups j, j + 1, ... cost when each simply keeps its most common value.
        later.assign(k + 1, 0);
        for (int j = k - 1; j >= 0; j--) {
            int most = 0;
            for (auto& [v, c] : groups[j]) most = max(most, c);
            later[j] = later[j + 1] + sizes[j] - most;
        }
        int result = choose(0, 0);
        return result;
    }
};
