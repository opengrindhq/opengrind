#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generateBinaryNumbers(int n) {
        vector<string> result;
        for (int i = 1; i <= n; i++) {
            string bits;
            for (int v = i; v > 0; v /= 2) bits.push_back(char('0' + v % 2));
            reverse(bits.begin(), bits.end());
            result.push_back(bits);
        }
        return result;
    }
};
