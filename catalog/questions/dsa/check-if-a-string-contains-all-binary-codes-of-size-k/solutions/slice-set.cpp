#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool hasAllCodes(string s, int k) {
        int total = 1 << k;
        int last = (int)s.size() - k;
        unordered_set<string> windows;
        for (int i = 0; i <= last; i++) {
            string window = s.substr(i, k);
            windows.insert(window);
        }
        return (int)windows.size() == total;
    }
};
