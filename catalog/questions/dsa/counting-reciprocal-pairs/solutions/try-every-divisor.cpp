using namespace std;

class Solution {
public:
    int countPairs(int n) {
        int square = n * n;
        int count = 0;
        for (int d = 1; d <= square; d++) {
            if (square % d == 0) {
                count++;  // one more pair: the x and y below
                int partner = square / d;
                [[maybe_unused]] int x = n + d;
                [[maybe_unused]] int y = n + partner;
            }
        }
        return count;
    }
};
