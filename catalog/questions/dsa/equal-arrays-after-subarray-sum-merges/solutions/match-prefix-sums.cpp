#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, vector<int>& b) {
        long long sa = 0, sb = 0;
        for (int x : a) sa += x;
        for (int y : b) sb += y;
        if (sa != sb) return -1;
        unordered_set<long long> seen;
        long long total = 0;
        for (int x : a) {
            total += x;
            seen.insert(total);
        }
        int count = 0;
        total = 0;
        for (int y : b) {
            total += y;
            if (seen.count(total)) count++;
        }
        return count;
    }
};
