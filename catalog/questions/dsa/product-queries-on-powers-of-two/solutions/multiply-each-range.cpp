#include <vector>
using namespace std;

class Solution {
public:
    vector<int> productQueries(int n, vector<vector<int>>& queries) {
        const long long MOD = 1000000007LL;
        // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
        vector<int> powers;
        for (int i = 0; (n >> i) > 0; i++) {
            if ((n >> i) & 1) powers.push_back(1 << i);
        }
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            long long product = 1;
            for (int j = left; j <= right; j++) {
                int power = powers[j];
                product = product * power % MOD;
            }
            answers.push_back((int)product);
        }
        return answers;
    }
};
