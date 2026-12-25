#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countDays(int days, vector<vector<int>>& meetings) {
        unordered_set<int> covered;
        for (const auto& meeting : meetings) {
            int start = meeting[0], end = meeting[1];
            for (int day = start; day <= end; day++) {
                covered.insert(day);
            }
        }
        return days - (int)covered.size();
    }
};
