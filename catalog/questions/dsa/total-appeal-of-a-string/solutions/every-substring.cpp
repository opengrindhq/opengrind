#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    long long appealSum(string s) {
        long long total = 0;
        for (int start = 0; start < (int)s.size(); start++) {
            unordered_set<char> seen;
            for (int end = start; end < (int)s.size(); end++) {
                seen.insert(s[end]);
                int appeal = seen.size();
                total += appeal;
            }
        }
        return total;
    }
};
