#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> validStrings(int n) {
        vector<string> result;
        for (int number = 0; number < (1 << n); number++) {
            string text(n, '0');
            for (int i = 0; i < n; i++) {
                if (number & (1 << (n - 1 - i))) text[i] = '1';
            }
            // The place of the first two zeros side by side, or npos.
            size_t pair = text.find("00");
            if (pair == string::npos) result.push_back(text);
        }
        return result;
    }
};
