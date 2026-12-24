class Solution {
public:
    bool isPerfectSquare(int num) {
        for (long long i = 1; i <= num; i++) {
            long long square = i * i;
            if (square == num) return true;
        }
        return false;
    }
};
