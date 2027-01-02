#include <vector>
using namespace std;

class Solution {
public:
    vector<int> cycleLengthQueries(int n, vector<vector<int>>& queries) {
        vector<int> out;
        out.reserve(queries.size());
        for (auto& q : queries) {
            int a = q[0], b = q[1];
            int edges = 0;
            while (a != b) {
                int larger = a > b ? a : b;
                int parent = larger / 2;
                if (a > b) a = parent;
                else b = parent;
                edges++;
            }
            int length = edges + 1;
            out.push_back(length);
        }
        return out;
    }
};
