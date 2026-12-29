#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftString(string s, vector<vector<int>>& shifts) {
        long long n = s.size();
        long long net = 0; // right moves add, left moves take away
        for (auto& op : shifts) {
            int direction = op[0], amount = op[1];
            if (direction == 1) {
                net += amount;
            } else {
                net -= amount;
            }
        }
        long long k = ((net % n) + n) % n; // % keeps the minus sign, so add n and reduce again
        long long cut = n - k;
        string rotated = s.substr(cut) + s.substr(0, cut);
        return rotated;
    }
};
