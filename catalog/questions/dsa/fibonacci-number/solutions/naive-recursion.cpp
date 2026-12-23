class Solution {
public:
    int fib(int n) {
        if (n < 2) return n;  // positions 0 and 1 hold 0 and 1
        int newer = fib(n - 1);
        int older = fib(n - 2);
        int total = older + newer;
        return total;
    }
};
