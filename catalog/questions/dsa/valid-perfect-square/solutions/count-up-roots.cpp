class Solution {
public:
    bool isPerfectSquare(int num) {
        long long i = 1;
        long long square = i * i;
        while (square <= num) { // past num, every later square is bigger still
            if (square == num) return true;
            i++;
            square = i * i;
        }
        return false;
    }
};
