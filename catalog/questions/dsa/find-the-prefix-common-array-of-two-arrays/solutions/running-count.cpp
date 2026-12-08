#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findThePrefixCommonArray(vector<int>& a, vector<int>& b) {
        int n = a.size();
        vector<bool> inA(n + 1, false), inB(n + 1, false);
        int common = 0;
        vector<int> result;
        for (int i = 0; i < n; i++) {
            int x = a[i], y = b[i];
            inA[x] = true;
            inB[y] = true;
            if (x == y) {
                common++;
            } else {
                if (inB[x]) common++;
                if (inA[y]) common++;
            }
            result.push_back(common);
        }
        return result;
    }
};
