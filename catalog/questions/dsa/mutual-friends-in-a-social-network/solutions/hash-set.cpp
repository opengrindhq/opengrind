#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> commonFriends(vector<vector<int>>& friends, int a, int b) {
        unordered_set<int> theirs(friends[b].begin(), friends[b].end());
        vector<int> out;
        for (int x : friends[a]) {
            if (theirs.count(x)) out.push_back(x);
        }
        sort(out.begin(), out.end());
        return out;
    }
};
