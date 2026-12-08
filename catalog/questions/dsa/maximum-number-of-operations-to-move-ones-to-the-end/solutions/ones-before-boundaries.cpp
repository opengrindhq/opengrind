#include <string>
using namespace std;

class Solution {
public:
    int maxOperations(string s) {
        long long onesSoFar = 0;
        long long total = 0;
        for (size_t i = 0; i < s.size(); i++) {
            if (s[i] == '1') {
                onesSoFar++;
            } else if (i > 0 && s[i - 1] == '1') {
                total += onesSoFar;
            }
        }
        return (int)total;
    }
};
