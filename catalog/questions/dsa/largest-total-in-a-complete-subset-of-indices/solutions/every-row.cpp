#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumSum(vector<int>& nums) {
        int n = nums.size();
        // Every square a product of two positions could be.
        unordered_set<int> squares;
        for (int r = 1; r <= n; r++) squares.insert(r * r);
        long long best = 0;
        vector<int> products(n);
        for (int i = 1; i <= n; i++) {
            // products[j - 1] is i * j, for every position j.
            for (int j = 1; j <= n; j++) products[j - 1] = i * j;
            long long total = 0;
            for (int j = 1; j <= n; j++) {
                if (squares.count(products[j - 1])) total += nums[j - 1];
            }
            best = max(best, total);
        }
        return best;
    }
};
