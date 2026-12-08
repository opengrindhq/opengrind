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
            if (it == pos.end()) continue;
            if (it->second < last) return false;
            last = it->second;
        }
        return true;
    }
};
