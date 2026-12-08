#include <cmath>
using namespace std;

class Solution {
public:
    int countTriples(int n) {
        int count = 0;
        for (int a = 1; a <= n; a++) {
            for (int b = 1; b <= n; b++) {
                int total = a * a + b * b;
                int c = (int)sqrt((double)total);
                while (c * c > total) c--;
                while ((c + 1) * (c + 1) <= total) c++;
                if (c <= n && c * c == total) count++;
            }
        }
        return count;
    }
};
