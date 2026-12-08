#include <vector>
using namespace std;

class Solution {
public:
    vector<int> cycleLengthQueries(int n, vector<vector<int>>& queries) {
        vector<int> out;
        out.reserve(queries.size());
        for (auto& q : queries) {
            int a = q[0], b = q[1];
            int da = 32 - __builtin_clz((unsigned)a);
            int db = 32 - __builtin_clz((unsigned)b);
            if (da > db) a >>= da - db;
            else if (db > da) b >>= db - da;
            int top = (a == b) ? a : a >> (32 - __builtin_clz((unsigned)(a ^ b)));
            int dt = 32 - __builtin_clz((unsigned)top);
            out.push_back(da + db - 2 * dt + 1);
        }
        return out;
    }
};
