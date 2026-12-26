#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> validArrangement(vector<vector<int>>& pairs) {
        vector<bool> used(pairs.size(), false);
        vector<vector<int>> arrangement;
        extend(-1, pairs, used, arrangement);
        return arrangement;
    }

private:
    // `end` is the number the line ends at. It is not read while the line is empty.
    bool extend(int end, vector<vector<int>>& pairs, vector<bool>& used, vector<vector<int>>& arrangement) {
        if (arrangement.size() == pairs.size()) {
            return true;
        }
        for (size_t i = 0; i < pairs.size(); i++) {
            int start = pairs[i][0], finish = pairs[i][1];
            if (used[i] || (!arrangement.empty() && start != end)) {
                continue;
            }
            used[i] = true;
            arrangement.push_back({start, finish});
            if (extend(finish, pairs, used, arrangement)) {
                return true;
            }
            arrangement.pop_back();
            used[i] = false;
        }
        return false;
    }
};
