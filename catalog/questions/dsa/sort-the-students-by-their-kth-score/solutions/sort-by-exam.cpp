#include <algorithm>
#include <functional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> sortTheStudents(vector<vector<int>>& score, int k) {
        vector<pair<int, int>> keys;  // exam k's score, then whose row it is
        for (int i = 0; i < (int)score.size(); i++) {
            keys.push_back({score[i][k], i});
        }
        sort(keys.begin(), keys.end(), greater<pair<int, int>>());
        vector<vector<int>> result;
        for (auto& [mark, i] : keys) {
            result.push_back(move(score[i]));  // the whole row moves, with no copying
        }
        return result;
    }
};
