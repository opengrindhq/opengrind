#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minEqualizeCost(vector<int>& a, vector<int>& b) {
        unordered_map<int, long long> diff;
        for (int x : a) diff[x]++;
        for (int y : b) diff[y]--;
        long long total = 0;
        for (auto& [value, d] : diff) {
            if (d % 2 != 0) return -1;
            total += (d < 0 ? -d : d) / 2 * value;
        }
        return total;
    }
};
