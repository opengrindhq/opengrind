using namespace std;

class Solution {
public:
    int countPairs(int n) {
        int count = 1;
        int m = n;
        for (int p = 2; p * p <= m; p++) {
            if (m % p == 0) {
                int e = 0;
                while (m % p == 0) {
                    m /= p;
                    e++;
                }
                count *= 2 * e + 1;
            }
        }
        if (m > 1) {
            count *= 3;
        }
        return count;
    }
};
