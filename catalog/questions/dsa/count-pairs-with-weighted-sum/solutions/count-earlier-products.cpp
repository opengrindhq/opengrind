#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairsWithWeightedSum(vector<int>& values, int x, int y, int total) {
        unordered_map<int, long long> seen;
        long long count = 0;
        for (int value : values) {
            int needed = total - value * y;
            auto found = seen.find(needed);
            long long matches = found != seen.end() ? found->second : 0;
            count += matches;
            int product = value * x;
            seen[product] += 1;
        }
        return count;
    }
};
