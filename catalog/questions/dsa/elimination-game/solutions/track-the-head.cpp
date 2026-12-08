class Solution {
public:
    int lastRemaining(int n) {
        long long head = 1, step = 1, remaining = n;
        bool fromLeft = true;
        while (remaining > 1) {
            if (fromLeft || remaining % 2 == 1) head += step;
            remaining /= 2;
            step *= 2;
            fromLeft = !fromLeft;
        }
        return (int)head;
    }
};
