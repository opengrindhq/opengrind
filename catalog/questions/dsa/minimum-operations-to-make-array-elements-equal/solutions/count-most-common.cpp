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
            best = max(best, ++counts[x]);
        }
        return (int)arr.size() - best;
    }
};
