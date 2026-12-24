#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> combine(int n, int k) {
        vector<vector<int>> result;
        vector<int> current;
        walk(n, k, 1, current, result);
        return result;
    }

private:
    void walk(int n, int k, int start, vector<int>& current, vector<vector<int>>& result) {
        if ((int)current.size() == k) {
            result.push_back(current);
            return;
        }
        int needed = k - (int)current.size();
        // Past this value too few numbers remain to fill the choice.
        int last = n - needed + 1;
        for (int value = start; value <= last; value++) {
            current.push_back(value);
            walk(n, k, value + 1, current, result);
            current.pop_back();
        }
    }
};
