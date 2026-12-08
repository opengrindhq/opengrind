#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBoomerangs(vector<vector<int>>& points) {
        int total = 0;
        for (const auto& a : points) {
            unordered_map<long long, int> groups;
            for (const auto& b : points) {
                long long dx = a[0] - b[0], dy = a[1] - b[1];
                groups[dx * dx + dy * dy]++;
            }
            for (const auto& entry : groups) {
                int m = entry.second;
                total += m * (m - 1);
            }
        }
        return total;
    }
};
