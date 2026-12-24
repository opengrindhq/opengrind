class Solution {
public:
    int integerBreak(int n) {
        // best[m] is the largest product when m is cut at least once. A 1 can't be cut, so best[1] stays 0.
        vector<int> best(n + 1, 0);
        for (int m = 2; m <= n; m++) {
            vector<int> products;
            for (int first = 1; first < m; first++) {
                int rest = m - first;
                int restMost = max(rest, best[rest]);  // keep the rest whole, or cut it at its best
                products.push_back(first * restMost);
            }
            best[m] = *max_element(products.begin(), products.end());
        }
        return best[n];
    }
};
