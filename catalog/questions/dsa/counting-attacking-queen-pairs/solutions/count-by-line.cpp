#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countAttackingPairs(int n, vector<int>& rows, vector<int>& cols) {
        unordered_map<int, long long> rowCounts, colCounts, diagonalCounts, antiCounts;
        for (size_t i = 0; i < rows.size(); i++) {
            int r = rows[i], c = cols[i];
            int diagonal = r - c, anti = r + c;
            rowCounts[r]++;
            colCounts[c]++;
            diagonalCounts[diagonal]++;
            antiCounts[anti]++;
        }
        vector<const unordered_map<int, long long>*> groups = {&rowCounts, &colCounts, &diagonalCounts, &antiCounts};
        long long total = 0;
        for (size_t g = 0; g < groups.size(); g++) {
            long long pairs = 0;
            for (const auto& entry : *groups[g]) {
                long long k = entry.second;
                pairs += k * (k - 1) / 2;
            }
            total += pairs;
        }
        return (int)(total % 1000000007LL);
    }
};
