#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long coloredCells(int n) {
        const vector<pair<int, int>> sides = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        set<pair<int, int>> blue = {{0, 0}};
        for (int i = 0; i < n - 1; i++) {
            set<pair<int, int>> newCells;
            for (const auto& [r, c] : blue) {
                for (const auto& [dr, dc] : sides) {
                    pair<int, int> cell = {r + dr, c + dc};
                    if (!blue.count(cell)) newCells.insert(cell);
                }
            }
            blue.insert(newCells.begin(), newCells.end());
        }
        return (long long) blue.size();
    }
};
