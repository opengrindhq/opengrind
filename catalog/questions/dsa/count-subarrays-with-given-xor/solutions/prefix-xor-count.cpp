#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithXor(vector<int>& arr, int target) {
        unordered_map<int, int> counts;
        counts[0] = 1;
        int running = 0, total = 0;
        for (int value : arr) {
            running ^= value;
            auto it = counts.find(running ^ target);
            if (it != counts.end()) total += it->second;
            counts[running]++;
        }
        return total;
    }
};
