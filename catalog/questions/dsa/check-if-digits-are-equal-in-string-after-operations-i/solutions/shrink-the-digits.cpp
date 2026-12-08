#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasSameDigits(string s) {
        vector<int> d;
        for (char c : s) d.push_back(c - '0');
        while (d.size() > 2) {
            // Each d[i] reads d[i + 1] before that one is overwritten, so the update runs in place.
            for (size_t i = 0; i + 1 < d.size(); i++) d[i] = (d[i] + d[i + 1]) % 10;
            d.pop_back();
        }
        return d[0] == d[1];
    }
};
