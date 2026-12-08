#include <vector>
using namespace std;

class Solution {
public:
    int largestPrimeFactor(int n) {
        int largest = -1;
        for (int d = 2; d * d <= n; d++) {
            while (n % d == 0) {
                largest = d;
                n /= d;
            }
        }
        if (n > 1) largest = n;
        return largest;
    }
};
