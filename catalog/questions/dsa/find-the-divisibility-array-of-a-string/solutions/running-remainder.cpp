#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> divisibilityArray(string word, int m) {
        vector<int> result;
        long long remainder = 0;
        for (char ch : word) {
            int digit = ch - '0';
            long long tens = remainder * 10;
            long long total = tens + digit;
            remainder = total % m;
            result.push_back(remainder == 0 ? 1 : 0);
        }
        return result;
    }
};
