#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        int n = citations.size();
        vector<int> buckets(n + 1, 0);
        for (int c : citations) buckets[min(c, n)]++;
        int reached = 0;
        for (int h = n; h >= 0; h--) {
            reached += buckets[h];
            if (reached >= h) return h;
        }
        return 0;
    }
};
