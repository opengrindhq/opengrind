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
            long long position = stones[i];
            for (int last : reach[i]) {
                int shorter = last - 1, longer = last + 1;
                for (int step = shorter; step <= longer; step++) {
                    long long landing = position + step;
                    if (step <= 0) continue;
                    auto found = index.find(landing);
                    if (found == index.end()) continue;
                    int j = found->second;
                    reach[j].insert(step);
                }
            }
        }
        return !reach[n - 1].empty();
    }
};
