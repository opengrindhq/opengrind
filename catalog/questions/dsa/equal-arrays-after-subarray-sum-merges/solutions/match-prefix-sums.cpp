#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualLength(vector<int>& a, vector<int>& b) {
        long long sum_a = 0, sum_b = 0;
        for (int x : a) sum_a += x;
        for (int y : b) sum_b += y;
        if (sum_a != sum_b) return -1;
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
