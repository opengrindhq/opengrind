using namespace std;

class Solution {
public:
    int findLoneSetBit(int n) {
        if (n > 0 && (n & (n - 1)) == 0) {
            int length = 0;
            while (n > 0) {
                n >>= 1;
                length++;
            }
            return length;
        }
        return -1;
    }
};
