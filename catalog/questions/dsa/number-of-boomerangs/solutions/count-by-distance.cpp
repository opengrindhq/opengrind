#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfBoomerangs(vector<vector<int>>& points) {
        int total = 0;
        for (const auto& a : points) {
            unordered_map<int, int> groups;
            for (const auto& b : points) {
                int dx = a[0] - b[0], dy = a[1] - b[1];
                int d = dx * dx + dy * dy;
                groups[d]++;
            }
            // A group of m equally distant points gives m * (m - 1) ordered pairs.
            int pairs = 0;
            for (const auto& entry : groups) {
                int m = entry.second;
                pairs += m * (m - 1);
            }
            total += pairs;
        }
        return total;
    }
};
