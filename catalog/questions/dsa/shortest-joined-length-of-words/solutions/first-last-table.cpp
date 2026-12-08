#include <algorithm>
#include <array>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeConcatenatedLength(vector<string>& words) {
        const int INF = INT_MAX / 2;
        using Table = array<array<int, 26>, 26>;
        // best[f][l]: the shortest joined string that starts with letter f and ends with letter l.
        Table best;
        for (auto& row : best) row.fill(INF);
        best[words[0].front() - 'a'][words[0].back() - 'a'] = (int)words[0].size();
        for (size_t i = 1; i < words.size(); i++) {
            const string& w = words[i];
            int f = w.front() - 'a', l = w.back() - 'a', m = (int)w.size();
            Table next;
            for (auto& row : next) row.fill(INF);
            for (int first = 0; first < 26; first++) {
                for (int last = 0; last < 26; last++) {
                    if (best[first][last] == INF) continue;
                    int cost = best[first][last];
                    // the word goes on the right
                    next[first][l] = min(next[first][l], cost + m - (last == f ? 1 : 0));
                    // the word goes on the left
                    next[f][last] = min(next[f][last], cost + m - (l == first ? 1 : 0));
                }
            }
            best = next;
        }
        int answer = INF;
        for (auto& row : best)
            for (int v : row) answer = min(answer, v);
        return answer;
    }
};
