#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int findMinimumOperations(string s1, string s2, string s3) {
        int shared = 0;
        int limit = min({(int)s1.size(), (int)s2.size(), (int)s3.size()});
        while (shared < limit && s1[shared] == s2[shared] && s2[shared] == s3[shared]) {
            shared++;
        }
        if (shared == 0) return -1;
        return (int)(s1.size() + s2.size() + s3.size()) - 3 * shared;
    }
};
