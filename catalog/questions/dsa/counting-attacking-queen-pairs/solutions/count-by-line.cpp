#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countAttackingPairs(int n, vector<int>& rows, vector<int>& cols) {
        unordered_map<int, long long> rowCounts, colCounts, diagCounts, antiCounts;
        for (size_t i = 0; i < rows.size(); i++) {
            rowCounts[rows[i]]++;
            colCounts[cols[i]]++;
            diagCounts[rows[i] - cols[i]]++;
            antiCounts[rows[i] + cols[i]]++;
        }
        auto pairs = [](const unordered_map<int, long long>& counts) {
            long long total = 0;
            for (const auto& kv : counts) total += kv.second * (kv.second - 1) / 2;
            return total;
        };
        long long total = pairs(rowCounts) + pairs(colCounts) + pairs(diagCounts) + pairs(antiCounts);
        return (int)(total % 1000000007LL);
    }
};
