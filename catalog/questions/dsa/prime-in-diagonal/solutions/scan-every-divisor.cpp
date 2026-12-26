#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(int v) {
        if (v < 2) return false;
        for (int d = 2; d < v; d++) {
            if (v % d == 0) return false;
        }
        return true;
    }

    int diagonalPrime(vector<vector<int>>& nums) {
        int n = nums.size();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int col : {i, n - 1 - i}) {
                int v = nums[i][col];
                if (v > best && isPrime(v)) best = v;
            }
        }
        return best;
    }
};
