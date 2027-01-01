#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countChar(const string& s, char c) {
        int n = s.size();
        vector<bool> counted(n, false);
        int count = 0;
        bool found = true;
        while (found) {
            found = false;
            for (int i = 0; i < n; i++) {
                if (s[i] == c && !counted[i]) {
                    counted[i] = true;
                    count++;
                    found = true;
                    break;
                }
            }
        }
        return count;
    }
};
