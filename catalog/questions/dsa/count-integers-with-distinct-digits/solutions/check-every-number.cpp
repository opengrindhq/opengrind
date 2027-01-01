#include <string>
using namespace std;

class Solution {
public:
    int countDistinctDigitNumbers(int n) {
        int count = 0;
        for (int x = 1; x <= n; x++) {
            string text = to_string(x);
            bool seen[10] = {false};
            bool distinct = true;
            for (char digit : text) {
                if (seen[digit - '0']) distinct = false;
                seen[digit - '0'] = true;
            }
            if (distinct) count++;
        }
        return count;
    }
};
