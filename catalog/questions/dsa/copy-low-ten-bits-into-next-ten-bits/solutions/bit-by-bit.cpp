using namespace std;

class Solution {
public:
    int copyBits(int n) {
        int answer = n;
        for (int i = 9; i >= 0; i--) {
            int bit = (n >> i) & 1;  // bit i of n
            int target = i + 10;     // the place it is copied to
            if (bit == 1) {
                answer |= 1 << target;
            } else {
                answer &= ~(1 << target);
            }
        }
        return answer;
    }
};
