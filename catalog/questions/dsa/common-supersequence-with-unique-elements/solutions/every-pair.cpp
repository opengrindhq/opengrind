#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasCommonSupersequence(vector<int>& arr1, vector<int>& arr2) {
        unordered_map<int, int> pos;
        for (int i = 0; i < (int)arr2.size(); i++) pos[arr2[i]] = i;
        for (int i = 0; i < (int)arr1.size(); i++) {
            int a = arr1[i];
            auto itA = pos.find(a);
            int pa = itA == pos.end() ? -1 : itA->second;
            if (pa < 0) continue;  // arr2 says nothing about a number it doesn't hold
            for (int j = i + 1; j < (int)arr1.size(); j++) {
                int b = arr1[j];
                auto itB = pos.find(b);
                int pb = itB == pos.end() ? -1 : itB->second;
                // a comes before b in arr1, so it must in arr2 too.
                if (pb >= 0 && pb < pa) return false;
            }
        }
        return true;
    }
};
