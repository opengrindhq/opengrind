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
        Table empty;
        for (auto& row : empty) row.fill(INF);
        // best[a][b]: length of the shortest joined string that starts with letter a and ends with letter b.
        Table best = empty;
        best[words[0].front() - 'a'][words[0].back() - 'a'] = (int)words[0].size();
        for (size_t i = 1; i < words.size(); i++) {
            const string& word = words[i];
            int f = word.front() - 'a', l = word.back() - 'a', m = (int)word.size();
            Table before = best;
            best = empty;
            for (int first = 0; first < 26; first++) {
                for (int last = 0; last < 26; last++) {
                    int cost = before[first][last];
                    if (cost == INF) continue;

                    // The word goes on the right: the string keeps its first letter and ends with the word's last.
                    int rightShared = last == f ? 1 : 0;
                    int right = cost + m - rightShared;
                    int rightHeld = best[first][l];
                    best[first][l] = min(rightHeld, right);

                    // The word goes on the left: the string starts with the word's first letter and keeps its last.
                    int leftShared = l == first ? 1 : 0;
                    int left = cost + m - leftShared;
                    int leftHeld = best[f][last];
                    best[f][last] = min(leftHeld, left);
                }
            }
        }
        int answer = INF;
        for (auto& row : best)
            for (int length : row) answer = min(answer, length);
        return answer;
    }
};
