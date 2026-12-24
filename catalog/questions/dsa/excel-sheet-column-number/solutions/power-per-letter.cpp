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
            long long place = 1; // 1 for the last letter, 26 times more for each place to its left
            for (int k = 0; k < n - 1 - i; k++) {
                place *= 26;
            }
            long long part = value * place;
            total += part;
        }
        return (int)total;
    }
};
