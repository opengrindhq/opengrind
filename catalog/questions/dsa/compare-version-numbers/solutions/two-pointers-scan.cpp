#include <string>
using namespace std;

class Solution {
public:
    int compareVersion(string version1, string version2) {
        size_t i = 0, j = 0;
        while (i < version1.size() || j < version2.size()) {
            long long a = 0, b = 0;
            // Read each revision as a number, then step past the dot after it.
            while (i < version1.size() && version1[i] != '.') {
                int digit = version1[i] - '0';
                a = a * 10 + digit;
                i++;
            }
            i++;
            while (j < version2.size() && version2[j] != '.') {
                int digit = version2[j] - '0';
                b = b * 10 + digit;
                j++;
            }
            j++;
            if (a != b) {
                return a < b ? -1 : 1;
            }
        }
        return 0;
    }
};
