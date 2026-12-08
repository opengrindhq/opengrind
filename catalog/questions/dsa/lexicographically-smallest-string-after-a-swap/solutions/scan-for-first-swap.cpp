#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string getSmallestString(string s) {
        for (size_t i = 0; i + 1 < s.size(); i++) {
            bool sameParity = (s[i] - s[i + 1]) % 2 == 0;
            if (s[i] > s[i + 1] && sameParity) {
                swap(s[i], s[i + 1]);
                break;
            }
        }
        return s;
    }
};
