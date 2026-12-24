#include <initializer_list>
using namespace std;

class Solution {
public:
    int nthUglyNumber(int n) {
        int count = 0;
        int x = 0;
        while (count < n) {
            x++;
            int rest = x;
            for (int factor : {2, 3, 5}) {
                while (rest % factor == 0) {
                    rest /= factor;
                }
            }
            if (rest == 1) count++;
        }
        return x;
    }
};
