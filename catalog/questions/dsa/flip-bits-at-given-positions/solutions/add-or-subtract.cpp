#include <vector>
using namespace std;

class Solution {
public:
    int flipBits(int num, vector<int>& positions) {
        int result = num;
        for (int p : positions) {
            int value = 1;
            for (int i = 1; i < p; i++) value *= 2;  // one position up is worth twice as much
            int bit = result / value % 2;
            int flipped;
            if (bit == 0) flipped = result + value;  // 0 becomes 1
            else flipped = result - value;           // 1 becomes 0
            result = flipped;
        }
        return result;
    }
};
