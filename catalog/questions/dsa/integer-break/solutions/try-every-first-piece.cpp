class Solution {
public:
    int integerBreak(int n) {
        int answer = 0;
        // n itself can't stay whole, so its first piece is always smaller than n.
        for (int first = 1; first < n; first++) {
            int rest = n - first;
            int restMost = best(rest);
            int product = first * restMost;
            answer = max(answer, product);
        }
        return answer;
    }

private:
    // The most a rest of m can give, kept whole or cut again.
    int best(int m) {
        int most = m;
        for (int first = 1; first < m; first++) {
            int rest = m - first;
            most = max(most, first * best(rest));
        }
        return most;
    }
};
