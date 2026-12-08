#include <string>
using namespace std;

class Solution {
public:
    int countDigits(string x) {
        long long n = stoll(x);
        int count = 0;
        while (n > 0) {
            n /= 10;
            count++;
        }
        return count;
    }
};
