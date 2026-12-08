#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualShare(vector<int>& boxes, int k) {
        unordered_map<int, long long> first;
        first[0] = 0;
        long long total = 0, best = -1;
        for (int x : boxes) {
            total += x;
            int r = (int)(total % k);
            auto it = first.find(r);
            if (it != first.end()) {
                best = max(best, total - it->second);
            } else {
                first[r] = total;
            }
        }
        return best >= 0 ? (int)(best / k) : -1;
    }
};
