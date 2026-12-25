class Solution {
public:
    int nthUglyNumber(int n, int a, int b, int c) {
        int x = 0, found = 0;
        while (true) {
            x++;
            int rest_a = x % a, rest_b = x % b, rest_c = x % c;
            if (rest_a == 0 || rest_b == 0 || rest_c == 0) {
                found++;  // at least one of the three divides x
            }
            if (found == n) {
                return x;
            }
        }
    }
};
