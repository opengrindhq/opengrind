#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> buildArray(vector<int>& target, int n) {
        // n is not needed: reading stops at the last target value.
        vector<string> ops;
        size_t want = 0;
        for (int x = 1; x <= target.back(); x++) {
            ops.push_back("Push");
            if (x == target[want]) {
                want++;
            } else {
                ops.push_back("Pop");
            }
        }
        return ops;
    }
};
