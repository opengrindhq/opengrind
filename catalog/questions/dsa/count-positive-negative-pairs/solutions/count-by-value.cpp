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
            int value = entry.first;
            long long times = entry.second;
            if (value > 0) {
                long long negatives = counts.count(-value) ? counts.at(-value) : 0;
                long long pairs = times * negatives;
                total += pairs;
            }
        }
        return total;
    }
};
