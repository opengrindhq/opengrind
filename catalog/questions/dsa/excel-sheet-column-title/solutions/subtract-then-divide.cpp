#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string convertToTitle(int columnNumber) {
        string letters;
        long long n = columnNumber;
        while (n > 0) {
            n -= 1;
            letters.push_back(static_cast<char>('A' + n % 26));
            n /= 26;
        }
        reverse(letters.begin(), letters.end());
        return letters;
    }
};
