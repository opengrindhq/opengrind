#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairsWithWeightedSum(vector<int>& values, int x, int y, int total) {
        unordered_map<int, long long> seen;
        long long count = 0;
        for (int v : values) {
            auto it = seen.find(total - v * y);
            if (it != seen.end()) count += it->second;
            seen[v * x] += 1;
        }
        return count;
    }
};
