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
            long long lamp_r = lamp[0], lamp_c = lamp[1];
            if (lit.insert({lamp_r, lamp_c}).second) {  // a lamp listed twice is still one lamp
                rows[lamp_r]++;
                cols[lamp_c]++;
                diagonals[lamp_r - lamp_c]++;
                anti[lamp_r + lamp_c]++;
            }
        }
        auto countOf = [](const map<long long, int>& m, long long key) {
            auto it = m.find(key);
            return it == m.end() ? 0 : it->second;
        };
        vector<int> answer;
        for (auto& query : queries) {
            long long r = query[0], c = query[1];
            long long diagonal = r - c, anti_diagonal = r + c;
            int in_row = countOf(rows, r), in_col = countOf(cols, c);  // lamps on, for each line through the cell
            int in_diagonal = countOf(diagonals, diagonal), in_anti = countOf(anti, anti_diagonal);
            bool illuminated = in_row > 0 || in_col > 0 || in_diagonal > 0 || in_anti > 0;
            answer.push_back(illuminated ? 1 : 0);
            for (long long dr = -1; dr <= 1; dr++) {
                for (long long dc = -1; dc <= 1; dc++) {
                    pair<long long, long long> cell = {r + dr, c + dc};
                    if (lit.erase(cell)) {
                        auto [lamp_r, lamp_c] = cell;
                        rows[lamp_r]--;
                        cols[lamp_c]--;
                        diagonals[lamp_r - lamp_c]--;
                        anti[lamp_r + lamp_c]--;
                    }
                }
            }
        }
        return answer;
    }
};
