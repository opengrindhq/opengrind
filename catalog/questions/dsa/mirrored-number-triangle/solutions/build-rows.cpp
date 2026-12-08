#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> pattern(int n) {
        vector<string> rows;
        for (int i = 1; i <= n; i++) {
            string s(n - i, ' ');
            for (int d = 1; d <= i; d++) s += char('0' + d);
            for (int d = i - 1; d >= 1; d--) s += char('0' + d);
            rows.push_back(s);
        }
        return rows;
    }
};
