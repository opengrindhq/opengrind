#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countEvenOddFrequencies(vector<int>& arr) {
        unordered_map<int, int> counts;
        for (int v : arr) counts[v]++;
        int odd = 0;
        for (auto& kv : counts) {
            if (kv.second % 2 == 1) odd++;
        }
        return {odd, (int)counts.size() - odd};
    }
};
