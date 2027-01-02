#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& strings) {
        int best = 0;  // no string is shorter than an empty one
        for (const string& s : strings) {
            int length = (int)s.size();
            if (length > best) {
                best = length;
            }
        }
        return best;
    }
};
