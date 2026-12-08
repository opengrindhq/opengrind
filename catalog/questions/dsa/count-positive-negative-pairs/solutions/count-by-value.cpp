#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& arr) {
        unordered_map<int, long long> counts;
        for (int v : arr) counts[v]++;
        long long total = 0;
        for (auto& entry : counts) {
            int v = entry.first;
            if (v > 0 && counts.count(-v)) total += entry.second * counts.at(-v);
        }
        return total;
    }
};
