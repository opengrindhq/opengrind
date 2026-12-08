#include <vector>
using namespace std;

class Solution {
public:
    int maximumPrimeDifference(vector<int>& nums) {
        // Trial division is enough for values up to 100.
        auto isPrime = [](int v) {
            if (v < 2) return false;
            for (int d = 2; d * d <= v; d++) {
                if (v % d == 0) return false;
            }
            return true;
        };
        int n = nums.size();
        int first = 0, last = n - 1;
        while (!isPrime(nums[first])) first++;
        while (!isPrime(nums[last])) last--;
        return last - first;
    }
};
