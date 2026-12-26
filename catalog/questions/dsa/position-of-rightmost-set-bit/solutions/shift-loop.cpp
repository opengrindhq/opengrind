using namespace std;

class Solution {
public:
    int rightmostSetBit(int n) {
        int position = 1;
        while ((n & 1) == 0) {
            n >>= 1;
            position += 1;
        }
        return position;
    }
};
