#include <cmath>
using namespace std;

class Solution {
public:
    int pivotInteger(int n) {
        long long grandTotal = (long long)n * (n + 1) / 2;
        long long root = (long long)sqrt((double)grandTotal);
        while (root * root > grandTotal) {
            root--;
        }
        while ((root + 1) * (root + 1) <= grandTotal) {
            root++;
        }
        return root * root == grandTotal ? (int)root : -1;
    }
};
