#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    bool checkInclusion(string s1, string s2) {
        int size = (int)s1.size(), n = (int)s2.size();
        string target = s1;
        sort(target.begin(), target.end());
        for (int start = 0; start <= n - size; start++) {
            string block = s2.substr(start, size);
            sort(block.begin(), block.end());
            if (block == target) return true;
        }
        return false;
    }
};
