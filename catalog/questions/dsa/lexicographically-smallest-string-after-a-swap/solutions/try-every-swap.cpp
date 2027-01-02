#include <algorithm>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string getSmallestString(string s) {
        string best = s;
        for (size_t i = 0; i + 1 < s.size(); i++) {
            char left = s[i], right = s[i + 1];
            bool sameParity = (left - right) % 2 == 0;
            string candidate = s;
            if (sameParity) {
                swap(candidate[i], candidate[i + 1]);
            }
            best = min(best, candidate);
        }
        return best;
    }
};
