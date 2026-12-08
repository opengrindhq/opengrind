#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> partitions(int n) {
        vector<vector<int>> result;
        vector<int> current;
        build(n, 1, current, result);
        return result;
    }

private:
    void build(int remaining, int smallest, vector<int>& current, vector<vector<int>>& result) {
        if (remaining == 0) {
            result.push_back(current);
            return;
        }
        for (int part = smallest; part <= remaining; part++) {
            current.push_back(part);
            build(remaining - part, part, current, result);
            current.pop_back();
        }
    }
};
