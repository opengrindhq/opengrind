#include <cmath>
using namespace std;

class Solution {
public:
    int bulbSwitch(int n) {
        // The floating-point root can land one step off, so check both neighbours before answering.
        long long root = (long long)sqrt((double)n);
        while (root * root > n) {
            root--;
        }
        while ((root + 1) * (root + 1) <= n) {
            root++;
        }
        return (int)root;
    }
};
