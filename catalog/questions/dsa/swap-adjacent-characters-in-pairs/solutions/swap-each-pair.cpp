#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    string swapPairs(string s) {
        for (size_t i = 0; i + 1 < s.size(); i += 2) {
            swap(s[i], s[i + 1]);
        }
        return s;
    }
};
