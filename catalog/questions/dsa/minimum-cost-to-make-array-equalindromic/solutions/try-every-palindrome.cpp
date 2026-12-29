#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(vector<int>& nums) {
        long long best = -1;
        long long start = 1;  // the smallest front half of this length
        for (int length = 1; length < 10; length++) {
            if (length > 1 && length % 2 == 1) start *= 10;
            // The front half fixes the whole palindrome, so walk the front halves.
            for (long long half = start; half < start * 10; half++) {
                string front = to_string(half);
                string back = length % 2 == 1 ? front.substr(0, front.size() - 1) : front;
                reverse(back.begin(), back.end());
                long long y = stoll(front + back);
                long long cost = 0;
                for (long long x : nums) cost += llabs(x - y);
                if (best < 0 || cost < best) best = cost;
            }
        }
        return best;
    }
};
