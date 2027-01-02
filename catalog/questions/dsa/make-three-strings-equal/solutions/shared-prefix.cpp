#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int findMinimumOperations(const string& s1, const string& s2, const string& s3) {
        int total = (int)(s1.size() + s2.size() + s3.size());
        int limit = (int)min({s1.size(), s2.size(), s3.size()});
        int shared = 0;
        while (shared < limit) {
            char letter1 = s1[shared], letter2 = s2[shared], letter3 = s3[shared];
            if (letter1 != letter2 || letter2 != letter3) break;
            shared++;
        }
        if (shared == 0) return -1;
        return total - 3 * shared;
    }
};
