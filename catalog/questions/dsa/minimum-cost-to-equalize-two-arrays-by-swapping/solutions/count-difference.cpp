#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minEqualizeCost(vector<int>& a, vector<int>& b) {
        unordered_map<int, int> counts;
        for (int x : a) counts[x]++;
        for (int y : b) counts[y]--;
        long long total = 0;
        for (auto& [value, diff] : counts) {
            if (diff % 2 != 0) return -1;
            int gap = diff < 0 ? -diff : diff;
            int crossing = gap / 2;
            long long cost = (long long) crossing * value;
            total += cost;
        }
        return total;
    }
};
