#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftString(string s, vector<vector<int>>& shifts) {
        int n = (int)s.size();
        for (auto& op : shifts) {
            int direction = op[0], amount = op[1];
            int k = amount % n; // full turns change nothing
            int cut = direction == 1 ? n - k : k;
            s = s.substr(cut) + s.substr(0, cut);
        }
        return s;
    }
};
