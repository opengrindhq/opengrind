#include <cmath>
using namespace std;

class Solution {
public:
    int pivotInteger(int n) {
        long long total = (long long)n * (n + 1) / 2;
        long long root = (long long)sqrt((double)total);
        while (root * root > total) {
            root--;
        }
        while ((root + 1) * (root + 1) <= total) {
            root++;
        }
        return root * root == total ? (int)root : -1;
    }
};
