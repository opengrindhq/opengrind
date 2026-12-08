#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shiftString(string s, vector<vector<int>>& shifts) {
        long long n = s.size();
        long long net = 0;
        for (auto& op : shifts) net += op[0] == 1 ? op[1] : -op[1];
        long long k = ((net % n) + n) % n;
        return s.substr(n - k) + s.substr(0, n - k);
    }
};
