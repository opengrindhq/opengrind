#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> coolSequence(int n) {
        if (n <= 2) return {-1};
        if (n == 3) return {2, 3, 25};
        vector<int> pool;
        for (int x = 4; x <= 60000; x++)
            if (x % 2 == 0 || x % 3 == 0) pool.push_back(x);
        int k = n - 2;
        vector<int> chosen(pool.begin(), pool.begin() + k);
        long long total = 0;
        for (int x : chosen) total += x;
        int d = (int)(((1 - total) % 6 + 6) % 6);
        if (d != 0) {
            int byRes[6];
            fill(byRes, byRes + 6, -1);
            for (int x : chosen)
                if (byRes[x % 6] < 0) byRes[x % 6] = x;
            for (int i = k; i < (int)pool.size(); i++) {
                int y = pool[i];
                int need = (int)(((y - d) % 6 + 6) % 6);
                if (byRes[need] >= 0) {
                    for (int j = 0; j < k; j++)
                        if (chosen[j] == byRes[need]) { chosen[j] = y; break; }
                    break;
                }
            }
        }
        vector<int> ans = {2, 3};
        ans.insert(ans.end(), chosen.begin(), chosen.end());
        return ans;
    }
};
