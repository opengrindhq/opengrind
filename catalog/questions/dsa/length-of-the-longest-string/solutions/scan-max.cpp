#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& strings) {
        int best = 0;
        for (const string& s : strings) {
            best = max(best, (int)s.size());
        }
        return best;
    }
};
