class Solution {
public:
    int mySqrt(int x) {
        long long root = 0;
        while (true) {
            long long guess = root + 1;
            long long square = guess * guess;
            if (square > x) {
                return (int)root;
            }
            root = guess;
        }
    }
};
