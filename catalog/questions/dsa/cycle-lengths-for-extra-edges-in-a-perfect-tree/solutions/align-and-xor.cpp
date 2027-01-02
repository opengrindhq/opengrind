#include <vector>
using namespace std;

class Solution {
public:
    vector<int> cycleLengthQueries(int n, vector<vector<int>>& queries) {
        vector<int> out;
        out.reserve(queries.size());
        for (auto& q : queries) {
            int a = q[0], b = q[1];
            // A label's row in the tree, counted from 1, is its number of bits.
            int da = 32 - __builtin_clz((unsigned)a);
            int db = 32 - __builtin_clz((unsigned)b);
            if (da > db) a >>= da - db;
            else if (db > da) b >>= db - da;
            // How many digits at the end, counting from the first one that differs. __builtin_clz(0) is undefined.
            int differ = a ^ b;
            int split = differ == 0 ? 0 : 32 - __builtin_clz((unsigned)differ);
            int top = a >> split;
            int dt = 32 - __builtin_clz((unsigned)top);
            int length = da + db - 2 * dt + 1;
            out.push_back(length);
        }
        return out;
    }
};
