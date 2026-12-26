#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& arr) {
        unordered_map<int, int> counts;
        int best = 0;
        for (int x : arr) {
            int c = ++counts[x];
            best = max(best, c);
        }
        // Keep the copies of the most common value. Change every other element once.
        return (int)arr.size() - best;
    }
};
