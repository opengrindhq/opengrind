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
        return oddCount <= k && k <= (int)s.size();
    }
};
