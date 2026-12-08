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
                original.insert(original.end(), need / 2, 0);
                need = 0;
                continue;
            }
            auto partner = count.find(2 * value);
            if (partner == count.end() || partner->second < need) return {};
            partner->second -= need;
            original.insert(original.end(), need, value);
            need = 0;
        }
        return original;
    }
};
