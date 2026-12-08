#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumLength(string s) {
        vector<int> count(26, 0);
        for (char ch : s) {
            count[ch - 'a']++;
        }
        int total = 0;
        for (int c : count) {
            // An odd count keeps one copy, an even count keeps two.
            if (c > 0) {
                total += (c % 2 == 1) ? 1 : 2;
            }
        }
        return total;
    }
};
