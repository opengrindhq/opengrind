#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        int n = citations.size();
        vector<int> buckets(n + 1, 0);
        for (int c : citations) {
            int bucket = min(c, n);  // h never goes above n, so a larger count can share the top bucket
            buckets[bucket]++;
        }
        int reached = 0;  // papers with at least h citations
        for (int h = n; h >= 0; h--) {
            reached += buckets[h];
            if (reached >= h) return h;
        }
        return 0;
    }
};
