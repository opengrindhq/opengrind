#include <algorithm>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    long long distinctAfterZeroRemoval(long long n) {
        unordered_set<long long> seen;
        for (long long x = 1; x <= n; x++) {
            string kept = to_string(x);
            kept.erase(remove(kept.begin(), kept.end(), '0'), kept.end());
            long long result = stoll(kept);
            seen.insert(result);
        }
        return seen.size();
    }
};
