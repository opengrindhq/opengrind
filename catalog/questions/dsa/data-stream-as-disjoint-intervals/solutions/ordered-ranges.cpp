#include <iterator>
#include <map>
#include <vector>
using namespace std;

class SummaryRanges {
    // Maps the first number of each range to its last number. Ranges never overlap or touch.
    map<int, int> ranges;

public:
    SummaryRanges() {}

    void addNum(int value) {
        auto above = ranges.upper_bound(value);  // the first range starting after value
        bool hasBelow = above != ranges.begin();
        if (hasBelow && prev(above)->second >= value) {
            return;  // already covered
        }
        bool joinsBelow = hasBelow && prev(above)->second + 1 == value;
        bool joinsAbove = above != ranges.end() && above->first == value + 1;
        if (joinsBelow && joinsAbove) {
            prev(above)->second = above->second;
            ranges.erase(above);
        } else if (joinsBelow) {
            prev(above)->second = value;
        } else if (joinsAbove) {
            int last = above->second;
            ranges.erase(above);
            ranges[value] = last;
        } else {
            ranges[value] = value;
        }
    }

    vector<vector<int>> getIntervals() {
        vector<vector<int>> result;
        for (const auto& [start, last] : ranges) {
            result.push_back({start, last});
        }
        return result;
    }
};
