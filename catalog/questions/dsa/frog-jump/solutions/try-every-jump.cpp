#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    bool canCross(vector<int>& stones) {
        int lastIndex = (int)stones.size() - 1;
        // Positions go up to 2^31 - 1, so a jump from one stone can pass the int range.
        unordered_map<long long, int> index;
        for (int i = 0; i <= lastIndex; i++) index[stones[i]] = i;
        // Each state is (index of the stone the frog is on, length of its last jump).
        // The first stone counts as a jump of 0, so the only first jump allowed is 1.
        vector<pair<int, int>> stack = {{0, 0}};
        while (!stack.empty()) {
            auto [i, last] = stack.back();
            stack.pop_back();
            if (i == lastIndex) return true;
            long long position = stones[i];
            int shorter = last - 1, longer = last + 1;
            for (int step = shorter; step <= longer; step++) {
                long long landing = position + step;
                if (step <= 0) continue;
                auto found = index.find(landing);
                if (found != index.end()) stack.push_back({found->second, step});
            }
        }
        return false;
    }
};
