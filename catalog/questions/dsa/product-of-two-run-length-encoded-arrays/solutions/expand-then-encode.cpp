#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> productRle(vector<vector<int>>& a, vector<vector<int>>& b) {
        vector<int> left = expand(a);
        vector<int> right = expand(b);
        vector<vector<int>> out;
        for (size_t k = 0; k < left.size(); k++) {
            int p = left[k] * right[k];
            if (!out.empty() && out.back()[0] == p) {
                out.back()[1]++;
            } else {
                out.push_back({p, 1});
            }
        }
        return out;
    }

private:
    vector<int> expand(vector<vector<int>>& blocks) {
        vector<int> values;
        for (auto& block : blocks) {
            values.insert(values.end(), block[1], block[0]);
        }
        return values;
    }
};
