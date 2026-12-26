#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findOriginalArray(vector<int>& changed) {
        if (changed.size() % 2 == 1) return {};
        map<int, int> count;
        for (int x : changed) count[x]++;
        vector<int> original;
        for (auto& entry : count) {
            int value = entry.first;
            int& need = entry.second;
            if (need == 0) continue;
            if (value == 0) {
                if (need % 2 == 1) return {};
                int pairs = need / 2;
                original.insert(original.end(), pairs, 0);
                need = 0;
                continue;
            }
            int partner = 2 * value;
            auto found = count.find(partner);
            int available = found == count.end() ? 0 : found->second;
            if (available < need) return {};
            found->second = available - need;
            original.insert(original.end(), need, value);
            need = 0;
        }
        return original;
    }
};
