#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> commonFriends(vector<vector<int>>& friends, int a, int b) {
        const vector<int>& theirs = friends[b];
        vector<int> out;
        for (int x : friends[a]) {
            if (find(theirs.begin(), theirs.end(), x) != theirs.end()) out.push_back(x);
        }
        sort(out.begin(), out.end());
        return out;
    }
};
