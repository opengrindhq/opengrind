#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxProduct(string s) {
        int n = s.size();
        // ends[i], starts[i]: the longest odd palindrome that ends, or starts, at place i. A single letter always does.
        vector<long long> ends(n, 1), starts(n, 1);
        for (int center = 0; center < n; center++) {
            int radius = 0;
            while (center - radius - 1 >= 0 && center + radius + 1 < n
                   && s[center - radius - 1] == s[center + radius + 1]) {
                radius++;
                long long length = 2LL * radius + 1;
                ends[center + radius] = max(ends[center + radius], length);
                starts[center - radius] = max(starts[center - radius], length);
            }
        }

        // left[i]: the longest inside s[0..i]. right[i]: the longest inside s[i..n-1].
        vector<long long> left = ends;
        for (int i = 1; i < n; i++) left[i] = max(left[i - 1], ends[i]);
        vector<long long> right = starts;
        for (int i = n - 2; i >= 0; i--) right[i] = max(right[i + 1], starts[i]);

        long long best = 0;
        for (int cut = 0; cut + 1 < n; cut++) {
            // The first piece stays in s[0..cut], the second in s[cut+1..n-1].
            long long before = left[cut], after = right[cut + 1];
            long long product = before * after;
            best = max(best, product);
        }
        return best;
    }
};
