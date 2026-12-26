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
            int added = 0;
            if (x == y) {
                added++;
            } else {
                if (inB[x]) added++;
                if (inA[y]) added++;
            }
            common += added;
            result.push_back(common);
        }
        return result;
    }
};
