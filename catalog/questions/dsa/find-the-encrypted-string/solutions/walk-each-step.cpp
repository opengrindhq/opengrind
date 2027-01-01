#include <string>
using namespace std;

class Solution {
public:
    string getEncryptedString(string s, int k) {
        int n = s.size();
        string result;
        for (int i = 0; i < n; i++) {
            int spot = i;
            char letter = s[spot];
            for (int step = 1; step <= k; step++) {
                spot++;
                if (spot == n) {
                    spot = 0;
                }
                letter = s[spot];
            }
            result += letter;
        }
        return result;
    }
};
