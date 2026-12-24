#include <string>
using namespace std;

class Solution {
public:
    int titleToNumber(string columnTitle) {
        long long total = 0;
        int n = columnTitle.size();
        for (int i = 0; i < n; i++) {
            char ch = columnTitle[i];
            int value = ch - 'A' + 1; // A is 1, Z is 26
            long long before = total * 26; // the columns in the full rows of 26 above this one
            total = before + value;
        }
        return (int)total;
    }
};
