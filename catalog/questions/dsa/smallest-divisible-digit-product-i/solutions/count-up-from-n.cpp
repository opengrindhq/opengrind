#include <string>
using namespace std;

class Solution {
public:
    int smallestNumber(int n, int t) {
        for (int x = n; ; x++) {
            int product = 1;
            for (char c : to_string(x)) {
                product *= c - '0';
            }
            if (product % t == 0) {
                return x;
            }
        }
    }
};
