#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasCommonSupersequence(vector<int>& arr1, vector<int>& arr2) {
        unordered_map<int, int> pos;
        for (int i = 0; i < (int)arr2.size(); i++) pos[arr2[i]] = i;
        int last = -1;
        for (int v : arr1) {
            auto it = pos.find(v);
            int p = it == pos.end() ? -1 : it->second;
            if (p < 0) continue;  // not in arr2, so it can't clash
            // Every shared number so far sits at last or before it.
            if (p < last) return false;
            last = p;
        }
        return true;
    }
};
