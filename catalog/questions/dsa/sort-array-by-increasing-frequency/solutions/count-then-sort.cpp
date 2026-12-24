#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> frequencySort(vector<int>& nums) {
        unordered_map<int, int> count;
        for (int v : nums) count[v]++;
        vector<int> ranked(nums);
        // Rarer values first; on equal counts, the larger value first.
        sort(ranked.begin(), ranked.end(), [&](int a, int b) {
            if (count[a] != count[b]) return count[a] < count[b];
            return a > b;
        });
        return ranked;
    }
};
