class Solution {
public:
    int numTrees(int n) {
        if (n <= 1) {
            return 1;  // an empty side and a single value have one shape each
        }
        int total = 0;
        for (int root = 1; root <= n; root++) {
            int left = root - 1;   // values smaller than the root
            int right = n - root;  // values larger than the root
            int leftWays = numTrees(left);
            int rightWays = numTrees(right);
            int trees = leftWays * rightWays;
            total += trees;
        }
        return total;
    }
};
