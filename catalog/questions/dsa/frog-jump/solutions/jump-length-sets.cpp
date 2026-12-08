#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool canCross(vector<int>& stones) {
        int n = stones.size();
        // Positions go up to 2^31 - 1, so a jump from one stone can pass the int range.
        unordered_map<long long, int> index;
        for (int i = 0; i < n; i++) index[stones[i]] = i;
        // reach[i] holds the lengths of the last jump with which the frog can land on stone i.
        // The first stone counts as a jump of 0, so the only first jump allowed is 1.
        vector<unordered_set<int>> reach(n);
        reach[0].insert(0);
        for (int i = 0; i < n; i++) {
            for (int last : reach[i]) {
                for (int step = last - 1; step <= last + 1; step++) {
                    if (step <= 0) continue;
                    auto found = index.find((long long)stones[i] + step);
                    if (found != index.end()) reach[found->second].insert(step);
                }
            }
        }
        return !reach[n - 1].empty();
    }
};
