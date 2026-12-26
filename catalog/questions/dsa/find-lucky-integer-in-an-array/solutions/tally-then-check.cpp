#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int findLucky(vector<int>& arr) {
        unordered_map<int, int> freq;
        for (int x : arr) {
            int count = freq[x] + 1;
            freq[x] = count;
        }
        int best = -1;
        for (const auto& [value, count] : freq) {
            if (value == count && value > best) best = value;
        }
        return best;
    }
};
