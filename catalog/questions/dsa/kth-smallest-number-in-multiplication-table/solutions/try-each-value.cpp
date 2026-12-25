#include <algorithm>
using namespace std;

class Solution {
public:
    int findKthNumber(int m, int n, int k) {
        int value = 1;
        while (true) {
            int atMost = 0;
            for (int i = 1; i <= m; i++) {
                atMost += min(n, value / i);
            }
            if (atMost >= k) {
                return value;
            }
            value++;
        }
    }
};
