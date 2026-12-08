#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& arr, int k) {
        unordered_map<int, long long> seen;
        long long total = 0;
        for (int x : arr) {
            int r = x % k;
            int need = (k - r) % k;
            total += seen[need];
            seen[r]++;
        }
        return total;
    }
};
