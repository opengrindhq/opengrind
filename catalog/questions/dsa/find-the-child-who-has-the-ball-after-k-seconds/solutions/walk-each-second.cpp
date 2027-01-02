class Solution {
public:
    int numberOfChild(int n, int k) {
        int child = 0, step = 1;
        for (int second = 1; second <= k; second++) {
            child += step;
            if (child == 0 || child == n - 1) {
                step = -step;
            }
        }
        return child;
    }
};
