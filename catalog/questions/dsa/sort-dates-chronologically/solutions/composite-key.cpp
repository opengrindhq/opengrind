#include <algorithm>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> sortDates(vector<vector<int>>& dates) {
        sort(dates.begin(), dates.end(), [](const vector<int>& a, const vector<int>& b) {
            return make_tuple(a[2], a[1], a[0]) < make_tuple(b[2], b[1], b[0]);
        });
        return dates;
    }
};
