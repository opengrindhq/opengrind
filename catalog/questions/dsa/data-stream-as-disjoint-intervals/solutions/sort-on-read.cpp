#include <set>
#include <vector>
using namespace std;

class SummaryRanges {
    vector<int> values;  // every number, in the order it arrived

public:
    SummaryRanges() {}

    void addNum(int value) {
        values.push_back(value);
    }

    vector<vector<int>> getIntervals() {
        set<int> numbers(values.begin(), values.end());  // sorted, each number once
        vector<vector<int>> ranges;
        for (int value : numbers) {
            if (!ranges.empty() && ranges.back()[1] + 1 == value) {
                ranges.back()[1] = value;
            } else {
                ranges.push_back({value, value});
            }
        }
        return ranges;
    }
};
