#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string orderlyQueue(string s, int k) {
        if (k >= 2) {
            sort(s.begin(), s.end());
            return s;
        }
        string best = s;
        for (size_t i = 1; i < s.size(); i++) {
            string rotated = s.substr(i) + s.substr(0, i);
            if (rotated < best) best = rotated;
        }
        return best;
    }
};
