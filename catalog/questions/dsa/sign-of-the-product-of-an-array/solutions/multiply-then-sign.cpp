#include <vector>
using namespace std;

class Solution {
public:
    int arraySign(vector<int>& nums) {
        // The exact product in blocks of nine digits, lowest first. Every block has the product's sign or is 0.
        const long long base = 1000000000;
        vector<long long> product = {1};
        for (int x : nums) {
            long long carry = 0;
            for (long long& block : product) {
                long long value = block * x + carry;
                block = value % base;
                carry = value / base;
            }
            if (carry != 0) product.push_back(carry);
        }
        // The highest block is 0 only when the whole product is 0.
        long long top = product.back();
        return (top > 0) - (top < 0);
    }
};
