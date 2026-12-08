using namespace std;

class Solution {
public:
    int countNumbersWithUniqueDigits(int n) {
        int total = 1;  // the number zero
        int ways = 9;   // one-digit numbers: first digit 1 to 9
        int freeDigits = 9;  // digits left for the next place after the first
        for (int length = 1; length <= n; length++) {
            total += ways;
            ways *= freeDigits;
            freeDigits--;
        }
        return total;
    }
};
