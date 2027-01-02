using namespace std;

class Solution {
public:
    int preimageSizeFZF(int k) {
        long long x = 0;
        long long zeroes = 0;  // 0! to 4! end in no zeroes
        while (zeroes < k) {
            x += 5;  // the numbers in between bring no five
            long long rest = x;
            int fives = 0;
            while (rest % 5 == 0) {
                rest /= 5;
                fives++;
            }
            zeroes += fives;
        }
        return zeroes == k ? 5 : 0;
    }
};
