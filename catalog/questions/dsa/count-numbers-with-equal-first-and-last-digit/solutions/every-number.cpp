#include <string>
using namespace std;

class Solution {
public:
    long long countEqualEnds(long long low, long long high) {
        long long count = 0;
        for (long long x = low; x <= high; x++) {
            string s = to_string(x);
            if (s.front() == s.back()) count += 1;
        }
        return count;
    }
};
