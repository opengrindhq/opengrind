class Solution {
public:
    int smallestFactorial(int n) {
        int m = 1, zeros = 0;
        while (zeros < n) {
            m += 1;
            int rest = m;
            while (rest % 5 == 0) {  // each 5 inside m makes one more zero
                zeros += 1;
                rest /= 5;
            }
        }
        return m;
    }
};
