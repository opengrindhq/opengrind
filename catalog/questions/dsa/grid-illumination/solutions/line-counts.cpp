#include <map>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> gridIllumination(int n, vector<vector<int>>& lamps, vector<vector<int>>& queries) {
        set<pair<long long, long long>> lit;
        map<long long, int> rows, cols, diagonals, anti;
        for (auto& lamp : lamps) {
            long long r = lamp[0], c = lamp[1];
            if (lit.insert({r, c}).second) {  // a lamp listed twice is still one lamp
                rows[r]++;
                cols[c]++;
                diagonals[r - c]++;
                anti[r + c]++;
            }
        }
        auto countOf = [](const map<long long, int>& m, long long key) {
            auto it = m.find(key);
            return it == m.end() ? 0 : it->second;
        };
        vector<int> answer;
        for (auto& query : queries) {
            long long r = query[0], c = query[1];
            bool illuminated = countOf(rows, r) > 0 || countOf(cols, c) > 0 ||
                               countOf(diagonals, r - c) > 0 || countOf(anti, r + c) > 0;
            answer.push_back(illuminated ? 1 : 0);
            for (long long dr = -1; dr <= 1; dr++) {
                for (long long dc = -1; dc <= 1; dc++) {
                    pair<long long, long long> cell = {r + dr, c + dc};
                    if (lit.erase(cell)) {
                        rows[cell.first]--;
                        cols[cell.second]--;
                        diagonals[cell.first - cell.second]--;
                        anti[cell.first + cell.second]--;
                    }
                }
            }
        }
        return answer;
    }
};
