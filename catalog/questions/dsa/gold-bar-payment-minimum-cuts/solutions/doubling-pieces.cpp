class Solution {
public:
    int minCuts(int days) {
        int pieces = 0;
        long long top = 0;
        while (top < days) {
            top = 2 * top + 1;
            pieces++;
        }
        return pieces - 1;
    }
};
