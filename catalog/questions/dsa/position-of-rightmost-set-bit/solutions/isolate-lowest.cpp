using namespace std;

class Solution {
public:
    int rightmostSetBit(int n) {
        int rightmost = n & -n;
        int position = 0;
        while (rightmost > 0) {
            rightmost >>= 1;
            position++;
        }
        return position;
    }
};
