class Solution {
public:
    int minSteps(int n) {
        int total = 0;
        int d = 2;
        while (n > 1) {  // n letters are still to explain
            while (n % d == 0) {
                total += d;  // the last jump: copy n / d letters once, paste d - 1 times
                n /= d;
            }
            d++;
        }
        return total;
    }
};
