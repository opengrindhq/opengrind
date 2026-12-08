using namespace std;

class Solution {
public:
    int rightmostSetBit(int n) {
        int lowest = n & -n;
        int position = 0;
        while (lowest > 0) {
            lowest >>= 1;
            position++;
        }
        return position;
    }
};
