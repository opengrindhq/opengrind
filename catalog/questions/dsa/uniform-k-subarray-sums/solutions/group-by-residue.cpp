#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minReplacements(vector<int>& arr, int k) {
        int kept = 0;
        for (int r = 0; r < k; r++) {
            unordered_map<int, int> counts;
            int common = arr[r];
            for (int i = r; i < (int)arr.size(); i += k) {
                int x = arr[i];
                counts[x]++;
                if (counts[x] > counts[common]) common = x;
            }
            int best = counts[common];
            kept += best;
        }
        return (int)arr.size() - kept;
    }
};
