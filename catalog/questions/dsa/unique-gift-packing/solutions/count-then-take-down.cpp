#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPacked(vector<int>& items) {
        unordered_map<int, int> count;
        for (int x : items) {
            count[x]++;
        }
        vector<int> freqs;
        for (auto& entry : count) {
            freqs.push_back(entry.second);
        }
        sort(freqs.rbegin(), freqs.rend());
        int total = 0;
        int cap = (int)items.size();
        for (int f : freqs) {
            int take = min(f, cap);
            if (take <= 0) {
                break;
            }
            total += take;
            cap = take - 1;
        }
        return total;
    }
};
