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
        int before = countBelow(spots, left);     // positions before the range
        int upTo = countBelow(spots, right + 1);  // positions at most right
        return upTo - before;
    }

private:
    unordered_map<int, vector<int>> positions;  // value -> its positions, in increasing order

    // How many positions in spots are below limit.
    int countBelow(const vector<int>& spots, int limit) {
        int lo = 0, hi = (int)spots.size();
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            int spot = spots[mid];
            if (spot < limit) lo = mid + 1;  // spot and every position before it are below limit
            else hi = mid;                   // spot and every position after it are at least limit
        }
        return lo;
    }
};
