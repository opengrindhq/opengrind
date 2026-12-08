#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxAlternatingSum(vector<int>& nums) {
        long long even = 0;
        long long odd = -(1LL << 60);
        for (int x : nums) {
            long long nextEven = max(even, odd - x);
            long long nextOdd = max(odd, even + x);
            even = nextEven;
            odd = nextOdd;
        }
        return max(even, odd);
    }
};
