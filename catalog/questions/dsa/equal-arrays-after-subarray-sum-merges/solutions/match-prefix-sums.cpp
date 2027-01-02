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
        long long total_a = 0, total_b = 0;
        int count = 0;
        for (int x : a) {
            total_a += x;
            seen.insert(total_a);
        }
        for (int y : b) {
            total_b += y;
            if (seen.count(total_b)) count++;
        }
        return count;
    }
};
