#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& arr, int k) {
        unordered_map<int, long long> seen; // remainder -> how many earlier values leave it
        long long total = 0;
        for (int x : arr) {
            int r = x % k;
            int need = (k - r) % k; // the outer % k turns k into 0 when r is 0
            auto found = seen.find(need);
            long long partners = found == seen.end() ? 0 : found->second;
            total += partners;
            seen[r]++;
        }
        return total;
    }
};
