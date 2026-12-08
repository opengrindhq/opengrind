#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int nthUglyNumber(int n) {
        vector<int> ugly(n, 1);
        // Each pointer is the index of the earliest ugly number whose multiple by that factor is still to come.
        int i2 = 0, i3 = 0, i5 = 0;
        for (int k = 1; k < n; k++) {
            int by2 = 2 * ugly[i2], by3 = 3 * ugly[i3], by5 = 5 * ugly[i5];
            ugly[k] = min(by2, min(by3, by5));
            // Move every pointer that produced the chosen number, so a tie is not listed twice.
            if (ugly[k] == by2) i2++;
            if (ugly[k] == by3) i3++;
            if (ugly[k] == by5) i5++;
        }
        return ugly[n - 1];
    }
};
