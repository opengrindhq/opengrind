#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int firstSharedIndex(string a, string b) {
        unordered_set<char> seen(b.begin(), b.end());
        for (int i = 0; i < (int)a.size(); i++) {
            if (seen.count(a[i])) return i;
        }
        return -1;
    }
};
