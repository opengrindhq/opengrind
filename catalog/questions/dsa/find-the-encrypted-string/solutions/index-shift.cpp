#include <string>
using namespace std;

class Solution {
public:
    string getEncryptedString(string s, int k) {
        int n = s.size();
        string result;
        for (int i = 0; i < n; i++) {
            int target = i + k;
            int spot = target % n;
            char letter = s[spot];
            result += letter;
        }
        return result;
    }
};
