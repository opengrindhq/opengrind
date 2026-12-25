#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canConstruct(string s, int k) {
        vector<bool> odd(26, false);
        int oddCount = 0;
        for (char ch : s) {
            int letter = ch - 'a';
            odd[letter] = !odd[letter];
            oddCount += odd[letter] ? 1 : -1;
        }
        int fewest = oddCount;    // each palindrome has room for one letter without a partner
        int most = (int)s.size(); // each palindrome needs at least one letter
        return fewest <= k && k <= most;
    }
};
