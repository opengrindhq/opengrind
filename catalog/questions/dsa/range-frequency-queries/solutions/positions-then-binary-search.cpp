#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class RangeFreqQuery {
public:
    RangeFreqQuery(vector<int>& arr) {
        for (int i = 0; i < (int)arr.size(); i++) positions[arr[i]].push_back(i);
    }

    int query(int left, int right, int value) {
        auto it = positions.find(value);
        if (it == positions.end()) return 0;
        const vector<int>& spots = it->second;
        return (int)(upper_bound(spots.begin(), spots.end(), right) - lower_bound(spots.begin(), spots.end(), left));
    }

private:
    unordered_map<int, vector<int>> positions;
};
