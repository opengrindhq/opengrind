class Solution {
public:
    int pivotInteger(int n) {
        for (int x = 1; x <= n; x++) {
            int left = 0;
            for (int number = 1; number <= x; number++) {
                left += number;
            }
            int right = 0;
            for (int number = x; number <= n; number++) {
                right += number;
            }
            if (left == right) {
                return x;
            }
        }
        return -1;
    }
};
