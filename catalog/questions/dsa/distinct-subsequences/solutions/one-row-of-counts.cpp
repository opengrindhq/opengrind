#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numDistinct(string s, string t) {
        int m = (int)t.size();
        vector<unsigned long long> ways(m + 1, 0);
        ways[0] = 1;
        for (char c : s) {
            for (int j = m; j >= 1; j--) {
                if (c == t[j - 1]) ways[j] += ways[j - 1];
            }
        }
        return (int)ways[m];
    }
};
