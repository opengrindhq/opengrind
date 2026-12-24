#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findLeastNumOfUniqueInts(vector<int>& arr, int k) {
        unordered_map<int, int> counts;
        for (int x : arr) {
            counts[x]++;
        }
        for (int removal = 0; removal < k; removal++) {
            int cheapest = counts.begin()->first;
            for (auto& entry : counts) {
                if (entry.second < counts[cheapest]) {
                    cheapest = entry.first;
                }
            }
            int left = counts[cheapest] - 1;
            counts[cheapest] = left;
            if (left == 0) {
                counts.erase(cheapest);
            }
        }
        return (int)counts.size();
    }
};
