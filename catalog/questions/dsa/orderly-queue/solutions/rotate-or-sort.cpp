#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string orderlyQueue(string s, int k) {
        if (k >= 2) {
            // Every order of the letters can be reached, so take the smallest order.
            sort(s.begin(), s.end());
            return s;
        }
        string best = s;
        for (size_t i = 0; i < s.size(); i++) {
            // i moves send the first i letters to the back.
            string front = s.substr(0, i), rest = s.substr(i);
            string rotated = rest + front;
            if (rotated < best) best = rotated;
        }
        return best;
    }
};
