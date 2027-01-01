#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countBinaryStrings(int n) {
        const long long MOD = 1000000007LL;
        vector<string> strings = {"0", "1"};
        for (int length = 2; length <= n; length++) {
            vector<string> withZero, withOne;
            for (const string& s : strings) {
                withZero.push_back(s + "0");
                if (s.back() == '0') withOne.push_back(s + "1");
            }
            strings = withZero;
            strings.insert(strings.end(), withOne.begin(), withOne.end());
        }
        return (int)((long long)strings.size() % MOD);
    }
};
