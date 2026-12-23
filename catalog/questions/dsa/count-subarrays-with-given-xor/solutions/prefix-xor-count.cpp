#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countSubarraysWithXor(vector<int>& arr, int target) {
        unordered_map<int, int> counts; // how many times each running XOR came up
        counts[0] = 1; // the empty start counts once
        int running = 0, total = 0;
        for (int value : arr) {
            running ^= value;
            int need = running ^ target; // the running XOR just before a subarray that ends here and gives target
            auto it = counts.find(need);
            int found = it != counts.end() ? it->second : 0;
            total += found;
            counts[running]++;
        }
        return total;
    }
};
